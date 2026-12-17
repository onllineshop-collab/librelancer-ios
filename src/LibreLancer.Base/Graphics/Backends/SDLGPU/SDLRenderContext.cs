using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using LibreLancer.Graphics.Vertices;
using LibreLancer.ImageLib;
using static LibreLancer.SDL3;
using static LibreLancer.SDL3.SDL_GPUTextureFormat;
using static LibreLancer.SDL3.SDL_GPUTextureType;
using static LibreLancer.SDL3.SDL_GPUTextureUsageFlags;

namespace LibreLancer.Graphics.Backends.SDLGPU;

class SDLRenderContext : IRenderContext
{
    public IntPtr Device;
    public IntPtr Window;
    public SDL_GPUShaderFormat BytecodeFormat;
    private string renderer;

    //caps
    public bool S3TC;
    public bool RGTC;
    public SDL_GPUTextureFormat DepthFormat;
    public SDL_GPUTextureFormat DepthStencilFormat;
    public SDLElementBuffer ImmediateElements;
    public bool IsDebug;
    //internal state
    private List<IntPtr> claimedWindows = new();
    private bool windowSupportsImmediate; // SDL_WindowSupportsGPUPresentMode is a slow query, cache.
    private HashSet<VertexInputDescription> vertexInputs = new();
    private SDL_GPUPresentMode currentPresentMode = (SDL_GPUPresentMode) (-1);
    public SDLRenderTarget2D WindowBackbuffer;
    public SDLTexture[] FragmentTextures = new SDLTexture[8];
    public SamplerState[] FragmentSamplers = new SamplerState[8];
    public SDLTexture[] VertexTextures = new SDLTexture[8];
    public SamplerState[] VertexSamplers = new SamplerState[8];
    private SDLTexture dummyTexture;
    private string? cacheFile;
    //uploads
    private const int MaxUploadCycleCount = 4;
    private const int TransferBufferSize = 16777216; //16MiB
    public IntPtr CopyPass;
    private IntPtr uploadCommandBuffer;
    private IntPtr bufferUploadBuffer;
    private int textureUploadCycleCount;
    private int bufferUploadCycleCount;
    private IntPtr textureUploadBuffer;
    private int textureUploadBufferOffset;
    private int bufferUploadBufferOffset;

    private IntPtr textureDownloadBuffer;
    private int textureDownloadBufferSize;
    private IntPtr[] nonAnisotropicSamplers = new IntPtr[64];
    private IntPtr[] anisotropicSamplers = new IntPtr[64];

    private List<(IntPtr Fence, Action Callback)> Fences = new();
    //renders
    private IRenderTarget? currentRenderTarget;
    private IntPtr renderPass;
    public RenderPassData PassData = RenderPassData.WithPipeline(IntPtr.Zero);
    private IntPtr renderCommandBuffer;
    private bool needNewRenderPass;
    private bool needNewGraphicsPipeline;
    // clears
    private Color4 nextClearColorValue;
    private bool nextClearDepth;
    private bool nextClearColor;
    private PipelineKey clearPipeline;
    // pipelines
    private VertexInputDescription? currentVertexInput;
    private IShader? currentShader;
    private PipelineKey pipelineKey;
    private Dictionary<PipelineKey, IntPtr> compiledPipelines = new();
    private List<SDLShader> allShaders = new();
    //camera
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    private struct CameraMatrices
    {
        public Matrix4x4 View;
        public Matrix4x4 Projection;
        public Matrix4x4 ViewProjection;
        public Vector3 CameraPosition;
        private float _padding;
    }

    private ulong cameraTag;
    private ulong setCameraTag = 0;
    private ulong uploadCameraTag = 0;
    private CameraMatrices matrices;
    private SDLStorageBuffer cameraBuffer;
    private SDLShader clearColorShader;
    private SDLShader clearDepthShader;

    //
    public record struct BoundStorage(SDLStorageBuffer Buffer, int Offset);

    public Dictionary<int, BoundStorage> StorageBindings = new();

    IntPtr FetchGraphicsPipeline()
    {
        if (currentShader is not SDLShader shader)
            throw new Exception("Shader cannot be null");
        if (!compiledPipelines.TryGetValue(pipelineKey, out var pipeline))
        {
            pipeline = pipelineKey.CreatePipeline(this, currentVertexInput, shader);
            compiledPipelines[pipelineKey] = pipeline;
        }
        return pipeline;
    }

    void BindGraphicsPipeline()
    {
        if (!needNewGraphicsPipeline)
            return;
        var pipeline = FetchGraphicsPipeline();
        if (pipeline != PassData.CurrentGraphicsPipeline)
        {
            SDL_BindGPUGraphicsPipeline(renderPass, pipeline);
            PassData = RenderPassData.WithPipelineAndViewport(pipeline,
                PassData.Viewport, PassData.DepthRange, PassData.Scissor);
        }
        needNewGraphicsPipeline = false;
    }

    SDL_GPUPresentMode GetPresentMode(bool vsync)
    {
        if (!vsync)
        {
            return windowSupportsImmediate
                ? SDL_GPUPresentMode.SDL_GPU_PRESENTMODE_IMMEDIATE
                : SDL_GPUPresentMode.SDL_GPU_PRESENTMODE_VSYNC;
        }
        else
        {
            return SDL_GPUPresentMode.SDL_GPU_PRESENTMODE_VSYNC;
            /*return SDL_WindowSupportsGPUPresentMode(Device, Window, SDL_GPUPresentMode.SDL_GPU_PRESENTMODE_MAILBOX)
                ? SDL_GPUPresentMode.SDL_GPU_PRESENTMODE_MAILBOX
                : SDL_GPUPresentMode.SDL_GPU_PRESENTMODE_VSYNC;*/
        }
    }


    private SDLRenderContext(IntPtr dev, IntPtr win, SDL_GPUShaderFormat bytecodeFormat, bool debug)
    {
        Device = dev;
        Window = win;
        BytecodeFormat = bytecodeFormat;
        claimedWindows.Add(win);
        IsDebug = debug;

        string driver = SDL_GetGPUDeviceDriver(dev);
        var props = SDL_GetGPUDeviceProperties(dev);
        renderer =
            $"{driver} - {SDL_GetStringProperty(props, SDL_PROP_GPU_DEVICE_DRIVER_NAME_STRING, "unknown driver")} " +
            $"{SDL_GetStringProperty(props, SDL_PROP_GPU_DEVICE_DRIVER_VERSION_STRING, "unknown version")} " +
            SDL_GetStringProperty(props, SDL_PROP_GPU_DEVICE_NAME_STRING, "unknown device");

        var bc1 = (bool)SDL_GPUTextureSupportsFormat(Device,
            SDL_GPU_TEXTUREFORMAT_BC1_RGBA_UNORM,
            SDL_GPU_TEXTURETYPE_2D,
            SDL_GPU_TEXTUREUSAGE_SAMPLER);
        var bc2 = (bool)SDL_GPUTextureSupportsFormat(Device,
            SDL_GPU_TEXTUREFORMAT_BC2_RGBA_UNORM,
            SDL_GPU_TEXTURETYPE_2D,
            SDL_GPU_TEXTUREUSAGE_SAMPLER);
        var bc3 = (bool)SDL_GPUTextureSupportsFormat(Device,
            SDL_GPU_TEXTUREFORMAT_BC3_RGBA_UNORM,
            SDL_GPU_TEXTURETYPE_2D,
            SDL_GPU_TEXTUREUSAGE_SAMPLER);
        S3TC = bc1 && bc2 && bc3;
        if (S3TC)
        {
            var bc4 = (bool)SDL_GPUTextureSupportsFormat(Device,
                SDL_GPU_TEXTUREFORMAT_BC4_R_UNORM,
                SDL_GPU_TEXTURETYPE_2D,
                SDL_GPU_TEXTUREUSAGE_SAMPLER);
            var bc5 = (bool)SDL_GPUTextureSupportsFormat(Device,
                SDL_GPU_TEXTUREFORMAT_BC5_RG_UNORM,
                SDL_GPU_TEXTURETYPE_2D,
                SDL_GPU_TEXTUREUSAGE_SAMPLER);
            RGTC = bc4 && bc5;
        }
        FLLog.Info("GPU", S3TC ? "S3TC Supported" : "No S3TC Support");
        FLLog.Info("GPU", RGTC ? "RGTC Supported" : "No RGTC Support");
        if (SDL_GPUTextureSupportsFormat(Device,
                SDL_GPU_TEXTUREFORMAT_D24_UNORM,
                SDL_GPU_TEXTURETYPE_2D,
                SDL_GPU_TEXTUREUSAGE_DEPTH_STENCIL_TARGET))
        {
            FLLog.Info("GPU", "D24 Depth Buffer");
            DepthFormat = SDL_GPU_TEXTUREFORMAT_D24_UNORM;
        }
        else
        {
            FLLog.Info("GPU", "D32F Depth Buffer");
            DepthFormat = SDL_GPU_TEXTUREFORMAT_D32_FLOAT;
        }
        if (SDL_GPUTextureSupportsFormat(Device,
                SDL_GPU_TEXTUREFORMAT_D24_UNORM_S8_UINT,
                SDL_GPU_TEXTURETYPE_2D,
                SDL_GPU_TEXTUREUSAGE_DEPTH_STENCIL_TARGET))
        {
            FLLog.Info("GPU", "D24S8 DepthStencil Buffer");
            DepthStencilFormat = SDL_GPU_TEXTUREFORMAT_D24_UNORM_S8_UINT;
        }
        else
        {
            FLLog.Info("GPU", "D32FS8 DepthStencil Buffer");
            DepthStencilFormat = SDL_GPU_TEXTUREFORMAT_D32_FLOAT_S8_UINT;
        }
        CreateWindowBackbuffer(true);
        WindowBackbuffer!.UpdatePipelineKey(ref pipelineKey);

        ResetUploadCommandBufferState();
        ResetRenderCommandBufferState();

        textureUploadBuffer = SDLChecked.SDL_CreateGPUTransferBuffer(Device, new()
        {
            props = 0,
            size = TransferBufferSize,
            usage = SDL_GPUTransferBufferUsage.SDL_GPU_TRANSFERBUFFERUSAGE_UPLOAD
        });
        bufferUploadBuffer = SDLChecked.SDL_CreateGPUTransferBuffer(Device, new()
        {
            props = 0,
            size = TransferBufferSize,
            usage = SDL_GPUTransferBufferUsage.SDL_GPU_TRANSFERBUFFERUSAGE_UPLOAD
        });

        ImmediateElements = new(this, 8192);
        var d = new SDLTexture2D(this, 1, 1, 1, SurfaceFormat.Bgra8, SDL_GPU_TEXTUREUSAGE_SAMPLER);
        d.SetData(0, null, [0, 0, 0, 255]);
        dummyTexture = d;
        for (int i = 0; i < 8; i++)
        {
            VertexSamplers[i] = SamplerState.LinearRepeat;
            VertexTextures[i] = dummyTexture;
            FragmentSamplers[i] = SamplerState.LinearRepeat;
            FragmentTextures[i] = dummyTexture;
        }

        //Default state
        pipelineKey.ColorWrite = true;
        pipelineKey.DepthWrite = true;
        pipelineKey.CullFaces = CullFaces.Back;
        pipelineKey.DepthEnabled = true;
        pipelineKey.DepthFunction = DepthFunction.LessEqual;
        pipelineKey.Blend = Graphics.BlendMode.Opaque;
        pipelineKey.StencilEnabled = false;
        Viewport = new(0, 0, WindowBackbuffer.Width, WindowBackbuffer.Height);

        //Camera State
        SetIdentityCamera();
        unsafe
        {
            cameraBuffer = new SDLStorageBuffer(1, sizeof(CameraMatrices), this);
            cameraBuffer.BeginStreaming();
            cameraBuffer.Data<CameraMatrices>(0) = matrices;
            cameraBuffer.EndStreaming(sizeof(CameraMatrices));
            uploadCameraTag = cameraTag;
        }
        StorageBindings[8] = new(cameraBuffer, 0);

        //Clear color shader
        using (var stream = typeof(SDLRenderContext).Assembly.GetManifestResourceStream("ClearArea.bin"))
        {
            var bundle = BytecodesBundle.FromStream(stream!);
            clearColorShader = new SDLShader(this, bundle.GetShader(0));
            allShaders.Add(clearColorShader);
            clearDepthShader = new SDLShader(this, bundle.GetShader(1));
            allShaders.Add(clearDepthShader);
        }

        windowSupportsImmediate =
            SDL_WindowSupportsGPUPresentMode(Device, Window, SDL_GPUPresentMode.SDL_GPU_PRESENTMODE_IMMEDIATE);

        if (SDL_GPUTextureSupportsSampleCount(Device, SDL_GPU_TEXTUREFORMAT_B8G8R8A8_UNORM,
                SDL_GPUSampleCount.SDL_GPU_SAMPLECOUNT_8))
        {
            MaxAntialias = AntialiasMode.MSAA8x;
        }
        else if (SDL_GPUTextureSupportsSampleCount(Device, SDL_GPU_TEXTUREFORMAT_B8G8R8A8_UNORM,
                     SDL_GPUSampleCount.SDL_GPU_SAMPLECOUNT_4))
        {
            MaxAntialias = AntialiasMode.MSAA4x;
        }
        else if (SDL_GPUTextureSupportsSampleCount(Device, SDL_GPU_TEXTUREFORMAT_B8G8R8A8_UNORM,
                     SDL_GPUSampleCount.SDL_GPU_SAMPLECOUNT_2))
        {
            MaxAntialias = AntialiasMode.MSAA2x;
        }
        else
        {
            MaxAntialias = AntialiasMode.SMAAUltra;
        }
    }

    static int SDL_VERSIONNUM(int major, int minor, int patch) =>
        (major) * 1000000 + (minor) * 1000 + (patch);

    static int SDL_VERSIONNUM_MAJOR(int version) =>
        ((version) / 1000000);

    static int SDL_VERSIONNUM_MINOR(int version) =>
        (((version) / 1000) % 1000);

    static int SDL_VERSIONNUM_MICRO(int version) =>
        ((version) % 1000);

    public static SDLRenderContext? Create(IntPtr sdlWin)
    {
        var v = SDL_GetVersion();
        FLLog.Info("SDL", $"Version: {SDL_VERSIONNUM_MAJOR(v)}.{SDL_VERSIONNUM_MINOR(v)}.{SDL_VERSIONNUM_MICRO(v)}");
        if (v < SDL_VERSIONNUM(3, 4, 0))
        {
            FLLog.Info("GPU", "SDL_GetVersion() reporting < 3.4.0, SDL_GPU disabled.");
            return null;
        }

        var debug = Platform.GetHintBoolean("librelancer_gpudebug", false);
        var props = SDL_CreateProperties();
        SDL_SetBooleanProperty(props, SDL_PROP_GPU_DEVICE_CREATE_SHADERS_SPIRV_BOOLEAN, true);
        SDL_SetBooleanProperty(props, SDL_PROP_GPU_DEVICE_CREATE_SHADERS_MSL_BOOLEAN, true);
        SDL_SetBooleanProperty(props, SDL_PROP_GPU_DEVICE_CREATE_SHADERS_DXIL_BOOLEAN,
            Platform.GetHintBoolean("librelancer_d3d12", false));
        // If we can't get hardware accelerated vulkan (e.g. it only returns lavapipe),
        // fall back to OpenGL. SW rendering can be handled there.
        SDL_SetBooleanProperty(props, "SDL.gpu.device.create.vulkan.requirehardwareacceleration", true);
        SDL_SetBooleanProperty(props, SDL_PROP_GPU_DEVICE_CREATE_DEBUGMODE_BOOLEAN, debug);

        var dev = SDL_CreateGPUDeviceWithProperties(props);
        if (dev == IntPtr.Zero)
        {
            FLLog.Info("GPU", $"SDL_CreateGPUDeviceWithProperties failed: {SDL_GetError()}.");
            return null;
        }
        var backendFormats = SDL_GetGPUShaderFormats(dev);
        SDL_GPUShaderFormat bytecodeFormat;
        if ((backendFormats & SDL_GPUShaderFormat.SDL_GPU_SHADERFORMAT_DXIL) != 0)
        {
            bytecodeFormat = SDL_GPUShaderFormat.SDL_GPU_SHADERFORMAT_DXIL;
        }
        else if ((backendFormats & SDL_GPUShaderFormat.SDL_GPU_SHADERFORMAT_MSL) != 0)
        {
            bytecodeFormat = SDL_GPUShaderFormat.SDL_GPU_SHADERFORMAT_MSL;
        }
        else if ((backendFormats & SDL_GPUShaderFormat.SDL_GPU_SHADERFORMAT_SPIRV) != 0)
        {
            bytecodeFormat = SDL_GPUShaderFormat.SDL_GPU_SHADERFORMAT_SPIRV;
        }
        else
        {
            FLLog.Error("GPU", $"Unknown shader format {backendFormats}");
            SDL_DestroyGPUDevice(dev);
            return null;
        }
        if (!SDL_ClaimWindowForGPUDevice(dev, sdlWin))
        {
            FLLog.Error("GPU", $"SDL_ClaimWindowForGPUDevice failed: {SDL_GetError()}");
            SDL_DestroyGPUDevice(dev);
            return null;
        }

        return new(dev, sdlWin, bytecodeFormat, debug);
    }




    public static Exception CreateException(string message) =>
        new Exception($"{message} ({SDL_GetError()})");

    public static void WarnSDL(string message) =>
        FLLog.Warning("GPU", $"{message} ({SDL_GetError()})");

    void ResetRenderCommandBufferState()
    {
        renderCommandBuffer = SDL_AcquireGPUCommandBuffer(Device);
        needNewRenderPass = true;
        needNewGraphicsPipeline = true;
    }


    void ResetUploadCommandBufferState()
    {
        uploadCommandBuffer = SDL_AcquireGPUCommandBuffer(Device);
        if (uploadCommandBuffer == IntPtr.Zero)
            throw CreateException("SDL_AcquireGPUCommandBuffer (upload) failed");

        BeginCopyPass();
        textureUploadCycleCount = 0;
        bufferUploadCycleCount = 0;
        textureUploadBufferOffset = 0;
        bufferUploadBufferOffset = 0;
    }

    static void SubmitBuffer_Checked(IntPtr cmdBuf)
    {
        if (!SDL_SubmitGPUCommandBuffer(cmdBuf))
            throw CreateException("SDL_SubmitGPUCommandBuffer failed");
    }

    void FlushUploadCommands()
    {
        EndCopyPass();
        SubmitBuffer_Checked(uploadCommandBuffer);

        ResetUploadCommandBufferState();
    }

    void FlushUploadCommandsAndAcquireFence(
        out IntPtr uploadFence)
    {
        EndCopyPass();
        uploadFence = SDL_SubmitGPUCommandBufferAndAcquireFence(
            uploadCommandBuffer);

        if (uploadFence == IntPtr.Zero)
        {
            WarnSDL("SDL_SubmitGPUCommandBufferAndAcquireFence failed");
        }
        ResetUploadCommandBufferState();
    }

    void FlushUploadCommandsAndStall()
    {
        Span<IntPtr> fences = stackalloc IntPtr[1];
        FlushUploadCommandsAndAcquireFence(out fences[0]);
        SDL_WaitForGPUFences(Device, true, fences, 1);
        SDL_ReleaseGPUFence(Device, fences[0]);
    }

    void FlushCommands()
    {

        EndCopyPass();
        SubmitBuffer_Checked(uploadCommandBuffer);
        ResetUploadCommandBufferState();

        EndRenderPass();
        SubmitBuffer_Checked(renderCommandBuffer);
        ResetRenderCommandBufferState();
    }

    public unsafe void SetBufferData(
        IntPtr buffer,
        int destOffset,
        ReadOnlySpan<byte> data,
        bool cycle)
    {
        IntPtr transferBuffer = bufferUploadBuffer;
        int transferOffset = bufferUploadBufferOffset;
        bool transferCycle = bufferUploadBufferOffset == 0;
        bool usingTemporaryTransferBuffer = false;

        if (data.Length >= TransferBufferSize)
        {
            var createInfo = new SDL_GPUTransferBufferCreateInfo()
            {
                usage = SDL_GPUTransferBufferUsage.SDL_GPU_TRANSFERBUFFERUSAGE_UPLOAD,
                size = (uint)data.Length,
                props = 0,
            };
            transferBuffer = SDLChecked.SDL_CreateGPUTransferBuffer(Device, createInfo);
            transferCycle = false;
            transferOffset = 0;
            usingTemporaryTransferBuffer = true;
        }
        else if (bufferUploadBufferOffset + data.Length >= TransferBufferSize)
        {
            if (bufferUploadCycleCount < MaxUploadCycleCount)
            {
                transferCycle = true;
                bufferUploadCycleCount += 1;
                bufferUploadBufferOffset = 0;
                transferOffset = 0;
            }
            else
            {
                FlushUploadCommands();
                transferCycle = true;
                transferOffset = 0;
            }
        }

        var bufptr = SDL_MapGPUTransferBuffer(Device, transferBuffer, transferCycle);
        var dest = new Span<byte>((void*)(bufptr + transferOffset), data.Length);
        data.CopyTo(dest);
        SDL_UnmapGPUTransferBuffer(Device, transferBuffer);
        SDL_UploadToGPUBuffer(
            CopyPass,
            new() {
                transfer_buffer = transferBuffer,
                offset = (uint)transferOffset
            },
            new() {
                buffer = buffer,
                offset = (uint)destOffset,
                size = (uint)data.Length
            },
            cycle);

        if (usingTemporaryTransferBuffer)
        {
            SDL_ReleaseGPUTransferBuffer(Device, transferBuffer);
        }
        else
        {
            bufferUploadBufferOffset += data.Length;
        }
    }

    public unsafe void SetTextureData(
        IntPtr texture,
        SDL_GPUTextureFormat format,
        int x,
        int y,
        int z,
        int w,
        int h,
        int d,
        int layer,
        int mipLevel,
        ReadOnlySpan<byte> data,
        bool cycleTexture)
    {
        if (w < 1 || h < 1 || d < 1)
            throw new InvalidOperationException("Bad dimensions");
        var transferOffset = MathHelper.Align(textureUploadBufferOffset, (int)SDL_GPUTextureFormatTexelBlockSize(format));
        var transferBuffer = textureUploadBuffer;
        bool transferCycle = transferOffset == 0;
        bool usingTemporaryTransferBuffer = false;

        if (data.Length >= TransferBufferSize)
        {
            var createInfo = new SDL_GPUTransferBufferCreateInfo()
            {
                usage = SDL_GPUTransferBufferUsage.SDL_GPU_TRANSFERBUFFERUSAGE_UPLOAD,
                size = (uint)data.Length,
                props = 0,
            };
            transferBuffer = SDLChecked.SDL_CreateGPUTransferBuffer(Device, createInfo);
            transferCycle = false;
            transferOffset = 0;
            usingTemporaryTransferBuffer = true;
        }
        else if (transferOffset + data.Length >= TransferBufferSize)
        {
            if (textureUploadCycleCount < MaxUploadCycleCount)
            {
                transferCycle = true;
                textureUploadCycleCount += 1;
                textureUploadBufferOffset = 0;
                transferOffset = 0;
            }
            else
            {
                FlushUploadCommands();
                transferCycle = true;
                transferOffset = 0;
            }
        }

        var bufptr = SDL_MapGPUTransferBuffer(Device, transferBuffer, transferCycle);
        var dest = new Span<byte>((void*)(bufptr + transferOffset), data.Length);
        data.CopyTo(dest);
        SDL_UnmapGPUTransferBuffer(Device, transferBuffer);

        SDL_UploadToGPUTexture(
            CopyPass,
            new()
            {
                transfer_buffer = transferBuffer,
                offset = (uint)transferOffset,
                pixels_per_row = 0,
                rows_per_layer = 0
            },
            new()
            {
                texture = texture,
                layer = (uint)layer,
                mip_level = (uint)mipLevel,
                x = (uint)x,
                y = (uint)y,
                z = (uint)z,
                w = (uint)w,
                h = (uint)h,
                d = (uint)d
            },
            cycleTexture
            );
        if (usingTemporaryTransferBuffer)
        {
            SDL_ReleaseGPUTransferBuffer(Device, transferBuffer);
        }
        else
        {
            textureUploadBufferOffset = transferOffset + data.Length;
        }
    }

    public unsafe Task<byte[]> GetTextureDataAsync(IntPtr texture, int x, int y, int w, int h, int layer, int mipLevel,
        int dataSize)
    {
        var asyncDownloadBuffer = SDLChecked.SDL_CreateGPUTransferBuffer(Device, new()
        {
            usage = SDL_GPUTransferBufferUsage.SDL_GPU_TRANSFERBUFFERUSAGE_DOWNLOAD,
            size = (uint)dataSize,
            props = 0
        });
        FlushCommands();
        SDL_DownloadFromGPUTexture(CopyPass, new()
            {
                texture = texture,
                x = (uint)x,
                y = (uint)y,
                z = (uint)0,
                w = (uint)w,
                h = (uint)h,
                d = (uint)0,
                layer = (uint)layer,
                mip_level = (uint)mipLevel
            },
            new()
            {
                transfer_buffer = asyncDownloadBuffer,
                offset = 0,
                pixels_per_row = 0,
                rows_per_layer = 0
            }
        );
        var ts = new TaskCompletionSource<byte[]>();
        FlushUploadCommandsAndAcquireFence(out var fence);
        AddFence(fence, () =>
        {
            var data = new byte[dataSize];
            var srcptr = SDL_MapGPUTransferBuffer(Device, asyncDownloadBuffer, false);
            var src = new Span<byte>((void*)srcptr, data.Length);
            src.CopyTo(data);
            SDL_UnmapGPUTransferBuffer(Device, asyncDownloadBuffer);
            SDL_ReleaseGPUTransferBuffer(Device, asyncDownloadBuffer);
            ts.SetResult(data);
        });
        return ts.Task;
    }

    public unsafe void GetTextureData(
        IntPtr texture,
        int x,
        int y,
        int z,
        int w,
        int h,
        int d,
        int layer,
        int mipLevel,
        Span<byte> data)
    {
        if (textureDownloadBuffer == IntPtr.Zero ||
            textureDownloadBufferSize < data.Length)
        {
            if(textureDownloadBuffer != IntPtr.Zero)
                SDL_ReleaseGPUTransferBuffer(Device, textureDownloadBuffer);
            textureDownloadBuffer = SDLChecked.SDL_CreateGPUTransferBuffer(Device, new()
            {
                usage = SDL_GPUTransferBufferUsage.SDL_GPU_TRANSFERBUFFERUSAGE_DOWNLOAD,
                size = (uint)data.Length,
                props = 0
            });
            textureDownloadBufferSize = data.Length;
        }
        // Flush rendering so the target data is up to date
        FlushCommands();
        SDL_DownloadFromGPUTexture(CopyPass, new()
            {
                texture = texture,
                x = (uint)x,
                y = (uint)y,
                z = (uint)z,
                w = (uint)w,
                h = (uint)h,
                d = (uint)d,
                layer = (uint)layer,
                mip_level = (uint)mipLevel
            },
            new()
            {
                transfer_buffer = textureDownloadBuffer,
                offset = 0,
                pixels_per_row = 0,
                rows_per_layer = 0
            }
        );
        FlushUploadCommandsAndStall();
        var srcptr = SDL_MapGPUTransferBuffer(Device, textureDownloadBuffer, false);
        var src = new Span<byte>((void*)srcptr, data.Length);
        src.CopyTo(data);
        SDL_UnmapGPUTransferBuffer(Device, textureDownloadBuffer);
    }

    void BeginCopyPass()
    {
        if (CopyPass != IntPtr.Zero)
        {
            return;
        }

        CopyPass = SDL_BeginGPUCopyPass(uploadCommandBuffer);
        if (CopyPass == IntPtr.Zero)
            throw CreateException("SDL_BeginGPUCopyPass failed");
    }

    void EndCopyPass()
    {
        if (CopyPass != IntPtr.Zero)
        {
            SDL_EndGPUCopyPass(CopyPass);
            CopyPass = IntPtr.Zero;
        }
    }

    void BeginRenderPass()
    {
        if (!needNewRenderPass)
        {
            return;
        }
        needNewRenderPass = false;
        EndRenderPass();
        needNewRenderPass = false;
        var target = (SDLRenderTarget)(currentRenderTarget ?? WindowBackbuffer);
        Span<SDL_GPUColorTargetInfo> colorInfo = stackalloc SDL_GPUColorTargetInfo[1];
        target.GetTargetInfo(out colorInfo[0], out var depthStencil);
        colorInfo[0].load_op =
            nextClearColor ? SDL_GPULoadOp.SDL_GPU_LOADOP_CLEAR : SDL_GPULoadOp.SDL_GPU_LOADOP_LOAD;
        colorInfo[0].store_op = colorInfo[0].resolve_texture != IntPtr.Zero
            ? SDL_GPUStoreOp.SDL_GPU_STOREOP_RESOLVE_AND_STORE :
              SDL_GPUStoreOp.SDL_GPU_STOREOP_STORE;
        if (nextClearColor)
        {
            colorInfo[0].clear_color = new()
            {
                r = nextClearColorValue.R,
                g = nextClearColorValue.G,
                b = nextClearColorValue.B,
                a = nextClearColorValue.A
            };
        }
        if (depthStencil.texture != IntPtr.Zero)
        {
            depthStencil.load_op =
                nextClearDepth ? SDL_GPULoadOp.SDL_GPU_LOADOP_CLEAR : SDL_GPULoadOp.SDL_GPU_LOADOP_LOAD;
            if (nextClearDepth)
            {
                depthStencil.clear_depth = 1f;
            }
            depthStencil.store_op = SDL_GPUStoreOp.SDL_GPU_STOREOP_STORE;
            if (target.HasStencil)
            {
                depthStencil.stencil_load_op =
                    nextClearDepth ? SDL_GPULoadOp.SDL_GPU_LOADOP_CLEAR : SDL_GPULoadOp.SDL_GPU_LOADOP_LOAD;
                depthStencil.stencil_store_op = SDL_GPUStoreOp.SDL_GPU_STOREOP_STORE;
            }
            else
            {
                depthStencil.stencil_load_op = SDL_GPULoadOp.SDL_GPU_LOADOP_DONT_CARE;
            }
        }

        nextClearColor = nextClearDepth = false;
        renderPass = SDL_BeginGPURenderPass(
            renderCommandBuffer,
            colorInfo,
            1,
            depthStencil
        );
        UpdateViewport();
        needNewGraphicsPipeline = true;
    }

    void EndRenderPass()
    {
        if (needNewRenderPass)
            BeginRenderPass();
        if (renderPass != IntPtr.Zero)
        {
            SDL_EndGPURenderPass(renderPass);
            renderPass = IntPtr.Zero;
        }
        needNewRenderPass = true;
        needNewGraphicsPipeline = true;
        PassData = RenderPassData.WithPipeline(IntPtr.Zero);
    }

    void UpdateViewport()
    {
        var tgt = (SDLRenderTarget)(currentRenderTarget ?? WindowBackbuffer);
        var vp = Viewport;
        var maxW = tgt.Width - vp.X;
        var maxH = tgt.Height - vp.Y;
        if (vp.Width > maxW)
            vp.Width = maxW;
        if (vp.Height > maxH)
            vp.Height = maxH;
        var dr = DepthRange;
        var sc = ScissorEnabled ? ScissorRect : vp;
        Rectangle.Clip(vp, sc, out sc);
        if (PassData.Viewport != vp ||
            PassData.DepthRange != dr)
        {
            PassData.Viewport = vp;
            PassData.DepthRange = dr;
            if (vp.Width <= 0 || vp.Height <= 0)
                throw new InvalidOperationException("Viewport dimensions cannot be 0,0");
            SDL_SetGPUViewport(renderPass, new SDL_GPUViewport()
            {
                x = vp.X,
                y = vp.Y,
                w = vp.Width,
                h = vp.Height,
                min_depth = dr.X,
                max_depth = dr.Y
            });
        }
        if (PassData.Scissor != sc)
        {
            PassData.Scissor = sc;
            SDL_SetGPUScissor(renderPass, new SDL_Rect()
            {
                x = sc.X, y = sc.Y, w = sc.Width, h = sc.Height
            });
        }
    }


    public VertexInputDescription GetVertexInputDescription(
        int vertexStride,
        int? instanceStride,
        ReadOnlySpan<SDL_GPUVertexAttribute> attributes)
    {
        var created = new VertexInputDescription(vertexStride, instanceStride, attributes);
        if (vertexInputs.TryGetValue(created, out var instance))
        {
            created.Dispose();
            return instance;
        }
        created.AssignID();
        vertexInputs.Add(created);
        return created;
    }

    public AntialiasMode MaxAntialias { get; set; }

    public int MaxAnisotropy => 16;

    public int AnisotropyLevel { get; set; }

    public bool SupportsWireframe => true;

    bool IsScissorClear()
    {
        if (!ScissorEnabled)
            return false;
        var vp = (SDLRenderTarget)(currentRenderTarget ?? WindowBackbuffer);
        return ScissorRect != new Rectangle(0, 0, vp.Width, vp.Height);
    }

    public void ClearAll(Color4 clearColor)
    {
        if (IsScissorClear())
        {
            ClearScissored(clearColor, true, true);
            return;
        }
        nextClearColor = true;
        nextClearDepth = true;
        nextClearColorValue = clearColor;
        needNewRenderPass = true;
    }

    public void ClearColorOnly(Color4 clearColor)
    {
        if (IsScissorClear())
        {
            ClearScissored(clearColor, true, false);
            return;
        }
        nextClearColor = true;
        nextClearColorValue = clearColor;
        needNewRenderPass = true;
    }

    public void ClearDepth()
    {
        if (IsScissorClear())
        {
            ClearScissored(Color4.Black, false, true);
            return;
        }
        nextClearDepth = true;
        needNewRenderPass = true;
    }

    unsafe void ClearScissored(Color4 color, bool writeColor, bool depth)
    {
        BeginRenderPass();
        var tgt = (SDLRenderTarget)(currentRenderTarget ?? WindowBackbuffer);
        tgt.UpdatePipelineKey(ref clearPipeline);
        clearPipeline.ColorWrite = writeColor;
        clearPipeline.CullEnabled = false;
        clearPipeline.DepthFunction = DepthFunction.Always;
        clearPipeline.DepthEnabled = depth;
        clearPipeline.DepthWrite = depth;
        if (tgt.HasStencil)
        {
            clearPipeline.StencilEnabled = true;
            clearPipeline.Stencil = new(StencilFunction.Always, StencilOperation.Replace, StencilOperation.Replace,
                StencilOperation.Replace, 0xFF);
        }
        else
        {
            clearPipeline.StencilEnabled = false;
        }
        clearPipeline.VertexInput = 0;
        var shader = depth ? clearDepthShader : clearColorShader;
        clearPipeline.Shader = shader.ID;
        if (!compiledPipelines.TryGetValue(clearPipeline, out var p))
        {
            p = clearPipeline.CreatePipeline(this, null, shader);
            compiledPipelines[clearPipeline] = p;
        }
        if (p != PassData.CurrentGraphicsPipeline)
        {
            SDL_BindGPUGraphicsPipeline(renderPass, p);
            PassData = RenderPassData.WithPipelineAndViewport(p,
                PassData.Viewport, PassData.DepthRange, PassData.Scissor);
        }
        UpdateViewport();
        SDL_PushGPUFragmentUniformData(renderCommandBuffer, 0, (IntPtr)(&color), 16);
        SDL_SetGPUStencilReference(renderPass, 0);
        SDL_DrawGPUPrimitives(renderPass, 3, 1, 0, 0);
        PassData = RenderPassData.WithPipelineAndViewport(p,
            PassData.Viewport, PassData.DepthRange, PassData.Scissor);
        needNewGraphicsPipeline = true;
    }

    public IShader CreateShader(ReadOnlySpan<byte> program)
    {
        var sh = new SDLShader(this, program);
        allShaders.Add(sh);
        return sh;
    }

    public IElementBuffer CreateElementBuffer(int count, bool isDynamic = false) =>
        new SDLElementBuffer(this, count);

    public IVertexBuffer CreateVertexBuffer(IVertexType type, int length, bool isStream = false) =>
        new SDLVertexBuffer(this, type, length, isStream);

    public IInstanceBuffer CreateInstanceBuffer(IVertexBuffer parent, IVertexType type, int length) =>
        new SDLInstanceBuffer(this, (SDLVertexBuffer)parent, type, length);

    public ITexture2D CreateTexture2D(int width, int height, int levelCount, SurfaceFormat format) =>
        new SDLTexture2D(this, width, height, levelCount, format, SDL_GPU_TEXTUREUSAGE_SAMPLER);

    public ITexture2D CreateTextureForRenderTarget(int width, int height, int levelCount, SurfaceFormat format) =>
        new SDLTexture2D(this, width, height, levelCount, format, SDL_GPU_TEXTUREUSAGE_SAMPLER | SDL_GPU_TEXTUREUSAGE_COLOR_TARGET);

    public ITextureCube CreateTextureCube(int size, int levelCount, SurfaceFormat format) =>
        new SDLTextureCube(this, size, levelCount, format);

    public IDepthBuffer CreateDepthBuffer(int width, int height, bool stencil) =>
        new SDLDepthBuffer(this, width, height, stencil, SDL3.SDL_GPUSampleCount.SDL_GPU_SAMPLECOUNT_1);

    public IRenderTarget2D CreateRenderTarget2D(ITexture2D texture, IDepthBuffer? buffer) =>
        new SDLRenderTarget2D(this, (SDLTexture2D)texture, buffer as SDLDepthBuffer);

    public IMultisampleTarget CreateMultisampleTarget(int width, int height, int samples) =>
        new SDLMultisampleTarget(this, width, height, samples switch
        {
            2 => SDL_GPUSampleCount.SDL_GPU_SAMPLECOUNT_2,
            4 => SDL_GPUSampleCount.SDL_GPU_SAMPLECOUNT_4,
            8 => SDL_GPUSampleCount.SDL_GPU_SAMPLECOUNT_8,
            _ => throw new ArgumentOutOfRangeException(nameof(samples))
        });

    public IStorageBuffer CreateStorageBuffer(int size, int stride) =>
        new SDLStorageBuffer(size, stride, this);

    public ushort BlendMode
    {
        get => pipelineKey.Blend;
        set
        {
            if (pipelineKey.Blend != value)
            {
                needNewGraphicsPipeline = true;
                pipelineKey.Blend = value;
            }
        }
    }

    public bool DepthEnabled
    {
        get => pipelineKey.DepthEnabled;
        set
        {
            if (pipelineKey.DepthEnabled != value)
            {
                needNewGraphicsPipeline = true;
                pipelineKey.DepthEnabled = value;
            }
        }
    }

    public bool CullEnabled
    {
        get => pipelineKey.CullEnabled;
        set
        {
            if (pipelineKey.CullEnabled != value)
            {
                needNewGraphicsPipeline = true;
                pipelineKey.CullEnabled = value;
            }
        }
    }

    public bool StencilEnabled
    {
        get => pipelineKey.StencilEnabled;
        set
        {
            if (pipelineKey.StencilEnabled != value)
            {
                needNewGraphicsPipeline = true;
                pipelineKey.StencilEnabled = value;
            }
        }
    }

    public bool ColorWrite
    {
        get => pipelineKey.ColorWrite;
        set
        {
            if (pipelineKey.ColorWrite != value)
            {
                needNewGraphicsPipeline = true;
                pipelineKey.ColorWrite = value;
            }
        }
    }

    public bool DepthWrite
    {
        get => pipelineKey.DepthWrite;
        set
        {
            if (pipelineKey.DepthWrite != value)
            {
                needNewGraphicsPipeline = true;
                pipelineKey.DepthWrite = value;
            }
        }
    }

    // Deferred state, set in viewport checks
    public Vector2 DepthRange { get; set; } = new Vector2(0, 1);

    public Vector2 PolygonOffset
    {
        get => pipelineKey.PolygonOffset;
        set
        {
            if (pipelineKey.PolygonOffset != value)
            {
                needNewGraphicsPipeline = true;
                pipelineKey.PolygonOffset = value;
            }
        }
    }

    public StencilTest Stencil
    {
        get => pipelineKey.Stencil;
        set
        {
            if (pipelineKey.Stencil != value)
            {
                needNewGraphicsPipeline = true;
                pipelineKey.Stencil = value;
            }
        }
    }

    public int StencilReference { get; set; }

    public DepthFunction DepthFunction
    {
        get => pipelineKey.DepthFunction;
        set
        {
            if (pipelineKey.DepthFunction != value)
            {
                needNewGraphicsPipeline = true;
                pipelineKey.DepthFunction = value;
            }
        }
    }

    public CullFaces CullFaces
    {
        get => pipelineKey.CullFaces;
        set
        {
            if (pipelineKey.CullFaces != value)
            {
                needNewGraphicsPipeline = true;
                pipelineKey.CullFaces = value;
            }
        }
    }

    public bool Wireframe
    {
        get => pipelineKey.Wireframe;
        set
        {
            if (pipelineKey.Wireframe != value)
            {
                needNewGraphicsPipeline = true;
                pipelineKey.Wireframe = value;
            }
        }
    }

    void SetRenderTarget(SDLRenderTarget? newTarget)
    {
        if (nextClearColor ||
            nextClearDepth)
        {
            if (!needNewRenderPass)
                throw new InvalidOperationException("State out of sync");
            BeginRenderPass();
        }
        currentRenderTarget = newTarget;
        var tgt = (SDLRenderTarget)(currentRenderTarget ?? WindowBackbuffer);
        tgt.UpdatePipelineKey(ref pipelineKey);
        needNewRenderPass = true;
    }

    void GpuDebugLabel(IntPtr commandBuffer, string label)
    {
        if (!IsDebug) return;
        SDL_InsertGPUDebugLabel(commandBuffer, label);
    }

    public unsafe void DrawGPUIndexedPrimitives(
        PrimitiveTypes primitives,
        VertexBufferBinding vertexBuffer,
        VertexInputDescription? vertexInput,
        SDLElementBuffer? elementBuffer,
        int baseVertex,
        int startIndex,
        int indexCount,
        int instanceCount = 1,
        int startInstance = 0)
    {
        if (currentShader is not SDLShader shader)
            throw new Exception("Cannot draw without a shader");
        // Set camera.
        if (cameraTag != uploadCameraTag)
        {
            cameraBuffer.BeginStreaming();
            cameraBuffer.Data<CameraMatrices>(0) = matrices;
            cameraBuffer.EndStreaming(sizeof(CameraMatrices));
            uploadCameraTag = cameraTag;
        }
        // State provided to the drawcall
        if (primitives != pipelineKey.PrimitiveType)
        {
            pipelineKey.PrimitiveType = primitives;
            needNewGraphicsPipeline = true;
        }
        if (currentVertexInput != vertexInput)
        {
            pipelineKey.VertexInput = (vertexInput?.ID) ?? 0;
            currentVertexInput = vertexInput;
            needNewGraphicsPipeline = true;
        }
        // Bind all our state
        BeginRenderPass();
        BindGraphicsPipeline();
        UpdateViewport();
        if (vertexBuffer != PassData.VertexBinding)
        {
            PassData.VertexBinding = vertexBuffer;
            PassData.NeedVertexBufferBind = true;
        }
        if (pipelineKey.StencilEnabled && PassData.CurrentStencilReference != StencilReference)
        {
            SDL_SetGPUStencilReference(renderPass, (byte)(uint)StencilReference);
            PassData.CurrentStencilReference = StencilReference;
        }

        if (elementBuffer != null &&
            PassData.ElementBuffer != elementBuffer.Buffer)
        {
            SDL_BindGPUIndexBuffer(renderPass,
                new SDL_GPUBufferBinding()
                {
                    buffer = elementBuffer.Buffer,
                    offset = 0
                }, SDL_GPUIndexElementSize.SDL_GPU_INDEXELEMENTSIZE_16BIT);
            PassData.ElementBuffer = elementBuffer.Buffer;
        }

        if (PassData.NeedVertexBufferBind)
        {
            var b = PassData.VertexBinding;
            SDL_BindGPUVertexBuffers(
                renderPass,
                0,
                new Span<SDL_GPUBufferBinding>(&b.Vertex, b.Count),
                (uint)b.Count);
            PassData.NeedVertexBufferBind = false;
        }

        shader.BindStorageBuffers(this, renderPass, renderCommandBuffer, ref PassData);
        shader.PushUniforms(renderCommandBuffer, ref PassData);
        shader.BindTextures(this, renderPass, ref PassData);

        GpuDebugLabel(renderCommandBuffer, "Draw");
        // draw!!!
        if (elementBuffer == null)
        {
            SDL_DrawGPUPrimitives(
                renderPass,
                (uint)indexCount,
                (uint)instanceCount,
                (uint)startIndex,
                (uint)startInstance);
        }
        else
        {
            SDL_DrawGPUIndexedPrimitives(
                renderPass,
                (uint)indexCount,
                (uint)instanceCount,
                (uint)startIndex,
                baseVertex,
                (uint)startInstance);
        }
    }

    public Rectangle ScissorRect { get; set; }

    public Rectangle Viewport { get; set; }

    public bool ScissorEnabled { get; set; }

    public IRenderTarget? RenderTarget
    {
        get => currentRenderTarget;
        set
        {
            if (currentRenderTarget != value)
            {
                SetRenderTarget(value as SDLRenderTarget);
            }
        }
    }

    public IShader? Shader
    {
        get => currentShader;
        set
        {
            if (currentShader != value)
            {
                currentShader = value;
                pipelineKey.Shader = (value as SDLShader)?.ID ?? 0;
                needNewGraphicsPipeline = true;
            }
        }
    }

    public void SetCamera(ICamera camera)
    {
        setCameraTag++;
        setCameraTag &= 0x3FFFFFFFFFFFFFFF; //top bit free (never ulong.MaxValue)
        cameraTag = (setCameraTag << 1) | 0x1; // cameraTag is never 0
        matrices.View = camera.View;
        matrices.Projection = camera.Projection;
        matrices.ViewProjection = camera.ViewProjection;
        matrices.CameraPosition = camera.Position;
    }

    public void SetIdentityCamera()
    {
        if (cameraTag == ulong.MaxValue)
        {
            return;
        }
        cameraTag = ulong.MaxValue;
        matrices.View = Matrix4x4.Identity;
        matrices.Projection = Matrix4x4.Identity;
        matrices.ViewProjection = Matrix4x4.Identity;
        matrices.CameraPosition = Vector3.Zero;
    }

    public bool HasFeature(GraphicsFeature feature) => feature switch
    {
        GraphicsFeature.GLES => false,
        GraphicsFeature.Anisotropy => true,
        GraphicsFeature.S3TC => S3TC,
        GraphicsFeature.DebugInfo => true,
        GraphicsFeature.LargeStorageBuffers => true,
        _ => throw new ArgumentOutOfRangeException(nameof(feature), feature, null)
    };

    public string GetRenderer() => renderer;

    public void MakeCurrent(IntPtr sdlWindow)
    {
        if (Window != sdlWindow)
        {
            currentPresentMode = (SDL_GPUPresentMode)(-1);
            Window = sdlWindow;
            windowSupportsImmediate = SDL_WindowSupportsGPUPresentMode(Device, Window, SDL_GPUPresentMode.SDL_GPU_PRESENTMODE_IMMEDIATE);
            if (!claimedWindows.Contains(sdlWindow))
            {
                if (!SDL_ClaimWindowForGPUDevice(Device, sdlWindow))
                {
                    throw CreateException("SDL_ClaimWindowForGPUDevice failed");
                }
                claimedWindows.Add(sdlWindow);
            }
            CreateWindowBackbuffer();
            Viewport = new(0, 0, WindowBackbuffer.Width, WindowBackbuffer.Height);
        }
    }

    void CreateWindowBackbuffer(bool initial = false)
    {
        var windowSize = GetDrawableSize(Window);
        windowSize = new(Math.Max(windowSize.X, 1), Math.Max(windowSize.Y, 1));
        // null to handle initial creation
        // called from constructor
        if (((SDLRenderTarget2D?)WindowBackbuffer) == null ||
            WindowBackbuffer.Width != windowSize.X ||
            WindowBackbuffer.Height != windowSize.Y)
        {
            // flush everything
            if(!initial)
                FlushCommands();
            if (WindowBackbuffer != null)
            {
                WindowBackbuffer.ColorTarget.Dispose();
                WindowBackbuffer.DepthTarget!.Dispose();
            }
            var ctarget = new SDLTexture2D(this, windowSize.X, windowSize.Y, 1,
                SurfaceFormat.Bgra8, SDL_GPU_TEXTUREUSAGE_COLOR_TARGET |
                                     SDL_GPU_TEXTUREUSAGE_SAMPLER);
            var dtarget = new SDLDepthBuffer(this, windowSize.X, windowSize.Y, false,
                SDL_GPUSampleCount.SDL_GPU_SAMPLECOUNT_1);
            WindowBackbuffer = new SDLRenderTarget2D(this, ctarget, dtarget);
        }
    }

    public void BeginFrame()
    {
        CreateWindowBackbuffer();
    }

    void ToExtents(int x, int y, int w, int h,
        out int left, out int right, out int top, out int bottom)
    {
        left = x;
        right = x + w;
        top = y;
        bottom = y + h;
    }

    public void Blit(in SDL_GPUBlitInfo blit)
    {
        if(blit.destination.w == 0 || blit.destination.h == 0)
        {
            return;
        }
        EndRenderPass();
        if (IsScissorClear()) // Apply scissor state
        {
            var dest = new Rectangle(
                (int)blit.destination.x,
                (int)blit.destination.y,
                (int)blit.destination.w,
                (int)blit.destination.h);
            if (!ScissorRect.Intersects(dest))
            {
                return;
            }
            var clipped = blit;
            ToExtents(dest.X, dest.Y, dest.Width, dest.Height,
                out var destLeft, out var destRight, out var destTop, out var destBottom);
            ToExtents(ScissorRect.X, ScissorRect.Y, ScissorRect.Width, ScissorRect.Height,
                out var scLeft, out var scRight, out var scTop, out var scBottom);
            var clippedLeft = Math.Max(destLeft, scLeft);
            var clippedTop = Math.Max(destTop, scTop);
            var clippedRight = Math.Min(destRight, scRight);
            var clippedBottom = Math.Min(destBottom, scBottom);

            var clipDest = new Rectangle(clippedLeft, clippedTop, clippedRight - clippedLeft, clippedBottom - clippedTop);
            if (clipDest.Width <= 0 || clipDest.Height <= 0)
                return;

            Rectangle source;
            int srcX = (int)clipped.source.x;
            int srcY = (int)clipped.source.y;
            int srcW = (int)clipped.source.w;
            int srcH = (int)clipped.source.h;
            int leftTrim = clippedLeft - destLeft;
            int topTrim = clippedTop - destTop;
            if (dest.Width == (int)clipped.source.w && dest.Height == (int)clipped.source.h)
            {
                // pixel-exact clipping
                source = new Rectangle(
                    srcX + leftTrim,
                    srcY + topTrim,
                    clipDest.Width,
                    clipDest.Height);
            }
            else
            {
                // scaled, so might be a bit tricky
                float leftFrac = (float)leftTrim / dest.Width;
                float topFrac = (float)topTrim / dest.Height;
                float widthFrac = (float)clipDest.Width / dest.Width;
                float heightFrac = (float)clipDest.Height / dest.Height;
                source = new Rectangle(
                    srcX + (int)MathF.Round(srcW * leftFrac),
                    srcY + (int)MathF.Round(srcH * topFrac),
                    (int)MathF.Round(srcW * widthFrac),
                    (int)MathF.Round(srcH * heightFrac));
            }

            clipped.source.x = (uint)source.X;
            clipped.source.y = (uint)source.Y;
            clipped.source.w = (uint)source.Width;
            clipped.source.h = (uint)source.Height;
            clipped.destination.x = (uint)clipDest.X;
            clipped.destination.y = (uint)clipDest.Y;
            clipped.destination.w = (uint)clipDest.Width;
            clipped.destination.h = (uint)clipDest.Height;
            SDL_BlitGPUTexture(renderCommandBuffer, clipped);
        }
        else
        {
            SDL_BlitGPUTexture(renderCommandBuffer, blit);
        }
    }

    public Image SwapAndTakeScreenshot(IntPtr sdlWindow, bool vsync, bool fullscreen)
    {
        var w = WindowBackbuffer.ColorTarget.Width;
        var h = WindowBackbuffer.ColorTarget.Height;
        var buf = new byte[w * h * 4];
        WindowBackbuffer.ColorTarget.GetData(buf);
        for (int i = 0; i < buf.Length; i += 4)
        {
            buf[i + 3] = 0xFF;
        }
        SwapWindow(sdlWindow, vsync, fullscreen);
        return new Image()
        {
            Width = w, Height = h, Alpha = false, Format = SurfaceFormat.Bgra8,
            Data = buf
        };
    }


    public void SwapWindow(IntPtr sdlWindow, bool vsync, bool fullscreen)
    {
        EndCopyPass();
        EndRenderPass();

        var presentMode = GetPresentMode(vsync);
        if (currentPresentMode != presentMode)
        {
            if (!SDL_SetGPUSwapchainParameters(Device, Window,
                    SDL_GPUSwapchainComposition.SDL_GPU_SWAPCHAINCOMPOSITION_SDR,
                    presentMode))
            {
                throw CreateException("SDL_SetGPUSwapchainParameters failed");
            }
            currentPresentMode = presentMode;
        }
        if (SDL_WaitAndAcquireGPUSwapchainTexture(renderCommandBuffer,
                sdlWindow, out var swapchainTexture, out var swapchainWidth, out var swapchainHeight))
        {
            SDL_BlitGPUTexture(renderCommandBuffer, new()
            {
                source = new()
                {
                    texture = WindowBackbuffer.ColorTarget.Texture,
                    mip_level = 0,
                    layer_or_depth_plane = 0,
                    x = 0,
                    y = 0,
                    w = (uint)WindowBackbuffer.Width,
                    h = (uint)WindowBackbuffer.Height,
                },
                destination = new()
                {
                    texture = swapchainTexture,
                    mip_level = 0,
                    layer_or_depth_plane = 0,
                    x = 0,
                    y = 0,
                    w = swapchainWidth,
                    h = swapchainHeight
                },
                load_op = SDL_GPULoadOp.SDL_GPU_LOADOP_DONT_CARE,
                flip_mode = SDL_FlipMode.SDL_FLIP_NONE,
                filter = SDL_GPUFilter.SDL_GPU_FILTER_LINEAR,
                cycle = false,
            });
        }
        FlushCommands();
    }



    public Point GetDrawableSize(IntPtr sdlWindow)
    {
        SDL_GetWindowSizeInPixels(sdlWindow, out  var width, out var height);
        return new Point(width, height);
    }

    public void AddFence(IntPtr fence, Action callback) => Fences.Add((fence, callback));

    public void QueryFences()
    {
        for (int i = 0; i < Fences.Count; i++)
        {
            if (SDL_QueryGPUFence(Device, Fences[i].Fence))
            {
                SDL_ReleaseGPUFence(Device, Fences[i].Fence);
                var cb = Fences[i].Callback;
                Fences.RemoveAt(i);
                i--;
                cb();
            }
        }
    }

    void CreateSampler(ref IntPtr sampler, SamplerState state, int maxAnisotropy)
    {
        if (sampler != IntPtr.Zero)
            return;
        sampler = SDL_CreateGPUSampler(Device, new()
        {
            mag_filter = state.Filtering.ToSDLMag(),
            min_filter = state.Filtering.ToSDLMin(),
            mipmap_mode = state.Filtering.ToSDLMip(),
            address_mode_u = state.WrapS.ToSDL(),
            address_mode_v = state.WrapT.ToSDL(),
            address_mode_w = SDL_GPUSamplerAddressMode.SDL_GPU_SAMPLERADDRESSMODE_CLAMP_TO_EDGE,
            max_anisotropy = maxAnisotropy,
            enable_anisotropy = maxAnisotropy > 1
        });
    }

    public IntPtr GetSampler(SamplerState samplerState)
    {
        var wrapS = (int)(samplerState.WrapS) << 2;
        var wrapT = (int)samplerState.WrapT;
        if (samplerState.Filtering != TextureFiltering.Anisotropic)
        {
            var filter = (int)(samplerState.Filtering) << 4;
            var index = filter | wrapS | wrapT;
            ref var s = ref nonAnisotropicSamplers[index];
            CreateSampler(ref s, samplerState, 1);
            return s;
        }
        else
        {
            var anisotropy = AnisotropyLevel;
            if (anisotropy < 2)
                return GetSampler(samplerState with { Filtering = TextureFiltering.Trilinear });
            var anisotropyIndex = (anisotropy >> 2) - (anisotropy >> 4);
            var index = (anisotropyIndex << 4) | wrapS | wrapT;
            ref var s = ref anisotropicSamplers[index];
            CreateSampler(ref s, samplerState, anisotropy);
            return s;
        }
    }


    public void FreeTexture(SDLTexture texture)
    {
        for (int i = 0; i < 8; i++)
        {
            if (FragmentTextures[i] == texture)
                FragmentTextures[i] = dummyTexture;
            if (VertexTextures[i] == texture)
                VertexTextures[i] = dummyTexture;
        }
    }
    public void SetTextureSlot(int slot, Texture? texture)
    {
        var t = (texture?.Backing as SDLTexture) ?? dummyTexture;
        FragmentTextures[slot] = t;
    }

    public void SetSamplerState(int slot, SamplerState state)
    {
        FragmentSamplers[slot] = state;
    }

    public void SetVertexTextureSlot(int slot, Texture? texture)
    {
        var t = (texture?.Backing as SDLTexture) ?? dummyTexture;
        VertexTextures[slot] = t;
    }

    public void SetVertexSamplerState(int slot, SamplerState state)
    {
        VertexSamplers[slot] = state;
    }

    public void DrawNoVertexBuffer(PrimitiveTypes type, int primitiveCount)
    {
        DrawGPUIndexedPrimitives(
            type,
            new(default,default,0),
            null,
            null,
            0,
            0,
            type.GetArrayLength(primitiveCount)
            );
    }

    public void EnablePipelineCaching(string cachePath)
    {
        cacheFile = cachePath;
        if (!PipelineCacheFile.TryRead(cachePath, out var cache))
        {
            FLLog.Warning("GPU", "Could not load pipeline cache");
            return;
        }
        for (int i = 0; i < cache.InputDescriptions.Count; i++)
        {
            if (vertexInputs.TryGetValue(cache.InputDescriptions[i], out var instance))
            {
                cache.InputDescriptions[i].Dispose();
                cache.InputDescriptions[i] = instance;
            }
            else
            {
                vertexInputs.Add(cache.InputDescriptions[i]);
                cache.InputDescriptions[i].AssignID();
            }
        }
        Dictionary<ShaderHash, SDLShader> shadersByHash = new();
        foreach(var sh in allShaders)
            shadersByHash.Add(sh.Hash, sh);

        SDLShader?[] shaders = new SDLShader?[cache.Shaders.Count];
        for (int i = 0; i < shaders.Length; i++)
        {
            if (!shadersByHash.TryGetValue(cache.Shaders[i], out shaders[i]))
            {
                FLLog.Warning("GPU", $"Missing cache shader {cache.Shaders[i]}");
            }
        }

        int cached = 0;
        foreach (var p in cache.Pipelines)
        {
            var k = p;
            var description = k.VertexInput != 0
                ? cache.InputDescriptions[(int)(k.VertexInput - 1)]
                : null;
            var shader = shaders[k.Shader];
            if (shader == null)
                continue;
            k.VertexInput = (description?.ID) ?? 0;
            k.Shader = shader.ID;
            if (!compiledPipelines.ContainsKey(k))
            {
                var pipeline = k.CreatePipeline(this, description, shader);
                compiledPipelines[k] = pipeline;
                cached++;
            }
        }
        FLLog.Info("GPU", $"Created {cached} pipelines from cache");
    }

    public void Dispose()
    {
        if (cacheFile == null)
            return;

        var cache = new PipelineCacheFile();
        Dictionary<uint, VertexInputDescription> keyToDescription = new();
        foreach(var input in vertexInputs)
            keyToDescription.Add(input.ID, input);
        Dictionary<uint, SDLShader> keyToShader = new();
        foreach (var sh in allShaders)
            keyToShader.Add(sh.ID, sh);

        Dictionary<VertexInputDescription, uint> descIndex = new();
        Dictionary<SDLShader, uint> shaderIndex = new();

        foreach (var k in compiledPipelines.Keys)
        {
            var toWrite = k;
            VertexInputDescription? desc = keyToDescription.GetValueOrDefault(k.VertexInput);
            if (desc != null)
            {
                if (!descIndex.TryGetValue(desc, out var value))
                {
                    cache.InputDescriptions.Add(desc);
                    value = (uint)descIndex.Count;
                    descIndex.Add(desc, value);
                }
                toWrite.VertexInput = value + 1;
            }
            else
                toWrite.VertexInput = 0;
            SDLShader sh = keyToShader[k.Shader];
            if (!shaderIndex.TryGetValue(sh, out toWrite.Shader))
            {
                toWrite.Shader = (uint)shaderIndex.Count;
                cache.Shaders.Add(sh.Hash);
                shaderIndex.Add(sh, toWrite.Shader);
            }
            cache.Pipelines.Add(toWrite);
        }
        cache.WriteCache(cacheFile);
        FLLog.Info("GPU", "Wrote pipeline cache file");
    }
}
