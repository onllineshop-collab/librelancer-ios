using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;
using LibreLancer.Graphics.Vertices;
using LibreLancer.ImageLib;
using Microsoft.Win32.SafeHandles;

namespace LibreLancer.Graphics.Backends.OpenGL;

internal class GLRenderContext : IRenderContext
{
    public bool SupportsWireframe => !GL.GLES;

    public AntialiasMode MaxAntialias { get; private set; }
    public int MaxAnisotropy { get; private set; }

    private int anisotropy;

    public int AnisotropyLevel
    {
        get => anisotropy;
        set
        {
            anisotropy = value;
            lastTextureApply = 7;
        }
    }

    internal struct GraphicsState
    {
        public bool DepthEnabled;
        public bool Wireframe;
        public Color4 ClearColor;
        public ushort BlendMode;
        public bool BlendEnabled;
        public bool CullEnabled;
        public CullFaces CullFaces;
        public bool StencilEnabled;
        public StencilTest Stencil;
        public int StencilReference;
        public bool ColorWrite;
        public bool DepthWrite;
        public bool ScissorEnabled;
        public Rectangle ScissorRect;
        public DepthFunction DepthFunction;
        public Vector2 DepthRange;
        public Rectangle Viewport;
        public Vector2 PolygonOffset;
        public IRenderTarget? RenderTarget;
        public IShader? Shader;
    }

    public record struct StorageBinding(GLAbstractStorage? Binding, IntPtr Start, IntPtr Length);

    internal StorageBinding[] RequestedStores = new StorageBinding[8];
    internal StorageBinding[] BoundStores = new StorageBinding[8];

    private GraphicsState requested;
    private GraphicsState applied;
    private int frontFace = GL.GL_CCW;

    // Used by the backend
    private string glVersion;
    private string glRenderer;
    private string renderName;
    private IntPtr glContext;
    public uint NullVAO;

    public bool SSBO;

    private List<(IntPtr Fence, Action Callback)> Fences = new();
    private GLTexture?[] textures = new GLTexture?[8];
    private SamplerState[] samplers = new SamplerState[8];
    private int lastTextureApply = 0;
    private GLTexture?[] vertexTextures = new GLTexture?[8];
    private SamplerState[] vertexSamplers = new SamplerState[8];
    private int lastVertexTextureApply = 0;
    private IStorageBuffer[] cameraBuffers = [];
    private int cameraBufferIndex = 0;

    private static int[] stencilFuncs =
    [
        GL.GL_NEVER,
        GL.GL_LESS,
        GL.GL_LEQUAL,
        GL.GL_GREATER,
        GL.GL_GEQUAL,
        GL.GL_EQUAL,
        GL.GL_NOTEQUAL,
        GL.GL_ALWAYS
    ];

    private static int[] stencilOps =
    [
        GL.GL_KEEP,
        GL.GL_ZERO,
        GL.GL_REPLACE,
        GL.GL_INCR,
        GL.GL_INCR_WRAP,
        GL.GL_DECR,
        GL.GL_DECR_WRAP,
        GL.GL_INVERT
    ];

    private GLRenderContext(IntPtr glContext)
    {
        this.glContext = glContext;
        glVersion = GL.GetString(GL.GL_VERSION);
        glRenderer = GL.GetString(GL.GL_RENDERER);
        renderName = $"OpenGL Renderer - {glVersion} ({glRenderer})";

        SSBO = false;
        if (GL.GL430)
        {
            FLLog.Info("GL", "At least GL 4.3 supported.");
            int maxBlocks;
            GL.GetIntegerv(GL.GL_MAX_VERTEX_SHADER_STORAGE_BLOCKS, out maxBlocks);
            SSBO = maxBlocks >= 2;
        }
        if (Platform.GetHintBoolean("librelancer_nossbo", false))
        {
            SSBO = false;
        }

        string storageTarget = SSBO ? "SSBOs" : "UBOs";
        FLLog.Info("GL", $"Storage target: {storageTarget}");
        InitState();
    }

    public static GLRenderContext? Create(IntPtr sdlWindow)
    {
        var ptr = CreateGLContext(sdlWindow);
        if (!GL.Extensions.InstancedArrays)
        {
            SDLGL_Delete(ptr);
            return null;
        }
        if (ptr != IntPtr.Zero)
        {
            return new GLRenderContext(ptr);
        }
        return null;
    }

    /// <summary>
    /// Create the render context for a GL ES context that is already current on this thread and is
    /// managed by the platform layer (used on iOS, where EAGL owns the window framebuffer).
    /// <paramref name="getProcAddress"/> resolves GL entry points, <paramref name="screenFramebuffer"/>
    /// is the FBO that represents the window, and <paramref name="width"/>/<paramref name="height"/> are
    /// the drawable size in pixels.
    /// </summary>
    public static GLRenderContext? CreateExternal(Func<string, IntPtr> getProcAddress, uint screenFramebuffer,
        int width, int height, bool isGles = true)
    {
        GL.ScreenFramebuffer = screenFramebuffer;
        GL.LoadNative(getProcAddress, isGles);
        if (!GL.Extensions.InstancedArrays)
        {
            return null;
        }
        var ctx = new GLRenderContext(IntPtr.Zero);
        ctx.FixedScreenWidth = width;
        ctx.FixedScreenHeight = height;
        ctx.ScreenHeight = height;
        return ctx;
    }

    // Non-zero when the window is owned by the platform layer (see CreateExternal)
    public int FixedScreenWidth { get; private set; }
    public int FixedScreenHeight { get; private set; }
    public bool ExternalWindow => FixedScreenWidth > 0;

    /// <summary>Update the drawable size after a rotation/resize of an external window.</summary>
    public void SetExternalSize(int width, int height)
    {
        FixedScreenWidth = width;
        FixedScreenHeight = height;
        ScreenHeight = height;
    }

    private static IntPtr CreateGLContext(IntPtr sdlWin)
    {
        IntPtr glcontext = IntPtr.Zero;

        if (Platform.GetHintString("librelancer_renderer", "").Equals("gles", StringComparison.OrdinalIgnoreCase) ||
            !CreateContextCore(sdlWin, out glcontext))
        {
            if (!CreateContextES(sdlWin, out glcontext))
            {
                return IntPtr.Zero;
            }
        }
        GL.LoadSDL(SDL3.Supported ? SDL3.SDL_GL_GetProcAddress : SDL2.SDL_GL_GetProcAddress);
        return glcontext;
    }

    private static IntPtr SDLGL_Create(IntPtr sdlWin, int major, int minor, bool gles)
    {
        if (SDL3.Supported)
        {
            const int SDL3_CORE = 0x1;
            const int SDL3_GLES = 0x4;
            SDL3.SDL_GL_SetAttribute(SDL3.SDL_GLAttr.SDL_GL_CONTEXT_MAJOR_VERSION, major);
            SDL3.SDL_GL_SetAttribute(SDL3.SDL_GLAttr.SDL_GL_CONTEXT_MINOR_VERSION, minor);
            SDL3.SDL_GL_SetAttribute(SDL3.SDL_GLAttr.SDL_GL_CONTEXT_PROFILE_MASK, gles ? SDL3_GLES : SDL3_CORE);
        }
        else
        {
            SDL2.SDL_GL_SetAttribute(SDL2.SDL_GLattr.SDL_GL_CONTEXT_MAJOR_VERSION, major);
            SDL2.SDL_GL_SetAttribute(SDL2.SDL_GLattr.SDL_GL_CONTEXT_MINOR_VERSION, minor);
            SDL2.SDL_GL_SetAttribute(SDL2.SDL_GLattr.SDL_GL_CONTEXT_PROFILE_MASK,
                (int)(gles
                    ? SDL2.SDL_GLprofile.SDL_GL_CONTEXT_PROFILE_ES
                    : SDL2.SDL_GLprofile.SDL_GL_CONTEXT_PROFILE_CORE));
        }
        return SDL3.Supported
            ? SDL3.SDL_GL_CreateContext(sdlWin)
            : SDL2.SDL_GL_CreateContext(sdlWin);
    }

    private static void SDLGL_Delete(IntPtr ctx)
    {
        if (SDL3.Supported)
            SDL3.SDL_GL_DestroyContext(ctx);
        else
            SDL2.SDL_GL_DeleteContext(ctx);
    }


    private static bool CreateContextCore(IntPtr sdlWin, out IntPtr ctx)
    {
        ctx = SDLGL_Create(sdlWin, 4, 3, false);
        if (ctx == IntPtr.Zero)
        {
            ctx = SDLGL_Create(sdlWin, 3, 1, false);
        }
        else
        {
            GL.GL430 = true;
        }
        if (ctx == IntPtr.Zero) return false;
        if (!GL.CheckStringSDL())
        {
            SDLGL_Delete(ctx);
            ctx = IntPtr.Zero;
        }
        return true;
    }

    private static bool CreateContextES(IntPtr sdlWin, out IntPtr ctx)
    {
        //mesa on raspberry pi OS won't give you a 3.1 context if you request it
        //but it will give you 3.1 if you request 3.0  ¯\_(ツ)_/¯
        ctx = SDLGL_Create(sdlWin, 3, 0, true);
        if (ctx == IntPtr.Zero) return false;
        if (!GL.CheckStringSDL(true))
        {
            SDLGL_Delete(ctx);
            ctx = IntPtr.Zero;
        }
        GL.GLES = true;
        return true;
    }

    void InitState()
    {
        GL.ClearColor(0f, 0f, 0f, 1f);
        GL.Enable(GL.GL_BLEND);
        GL.Enable(GL.GL_DEPTH_TEST);
        GL.BlendFuncSeparate(GL.GL_SRC_ALPHA, GL.GL_ONE_MINUS_SRC_ALPHA, GL.GL_ONE, GL.GL_ONE_MINUS_SRC_ALPHA);
        GL.DepthFunc(GL.GL_LEQUAL);
        GL.Enable(GL.GL_CULL_FACE);
        GL.CullFace(GL.GL_BACK);
        GL.GenVertexArrays(1, out NullVAO);
        int ms;
        GL.GetIntegerv(GL.GL_MAX_SAMPLES, out ms);
        MaxAntialias = ms switch
        {
            >= 8 => AntialiasMode.MSAA8x,
            >= 4 => AntialiasMode.MSAA4x,
            >= 2 => AntialiasMode.MSAA2x,
            _ => AntialiasMode.SMAAUltra
        };
        if (GL.Extensions.Anisotropy)
        {
            int af;
            GL.GetIntegerv(GL.GL_MAX_TEXTURE_MAX_ANISOTROPY_EXT, out af);
            MaxAnisotropy = af;
            FLLog.Debug("GL", "Max Anisotropy: " + af);
        }
        else
        {
            MaxAnisotropy = 0;
            FLLog.Debug("GL", "Anisotropic Filter Not Supported!");
        }

        applied = new GraphicsState();
        applied.BlendEnabled = true;
        applied.ClearColor = Color4.Black;
        applied.DepthEnabled = true;
        applied.CullEnabled = true;
        applied.CullFaces = CullFaces.Back;
        applied.BlendMode = Graphics.BlendMode.Normal;
        applied.ScissorEnabled = false;
        applied.DepthFunction = DepthFunction.LessEqual;
        applied.DepthRange = new Vector2(0, 1);
        applied.ColorWrite = true;
        applied.DepthWrite = true;
        applied.StencilEnabled = false;
        applied.Stencil = StencilTest.Default;
        requested = applied;

        SetIdentityCamera();
        unsafe
        {
            // A camera change can happen several times in a single frame (Thn Z ranges), and
            // remapping a UBO that earlier draws in this frame still reference stalls the GPU
            // pipeline.  Rotate over a ring of tiny camera UBOs instead.
            cameraBuffers = new IStorageBuffer[24];
            for (int i = 0; i < cameraBuffers.Length; i++)
                cameraBuffers[i] = CreateStorageBuffer(1, sizeof(CameraMatrices));
            cameraBufferIndex = 0;
            var cameraBuffer = cameraBuffers[0];
            cameraBuffer.BeginStreaming();
            cameraBuffer.Data<CameraMatrices>(0) = matrices;
            cameraBuffer.EndStreaming(sizeof(CameraMatrices));
            uploadCameraTag = cameraTag;
            cameraBuffer.BindTo(8,0,sizeof(CameraMatrices));
        }
    }


    public void AddFence(IntPtr fence, Action callback) => Fences.Add((fence, callback));

    public void QueryFences()
    {
        for (int i = 0; i < Fences.Count; i++)
        {
            var r = GL.ClientWaitSync(Fences[i].Fence, 0, 0);
            if (r == GL.GL_CONDITION_SATISFIED ||
                r == GL.GL_ALREADY_SIGNALED)
            {
                GL.DeleteSync(Fences[i].Fence);
                var cb = Fences[i].Callback;
                Fences.RemoveAt(i);
                i--;
                cb();
            }
        }
    }

    public void SetTextureSlot(int slot, Texture? texture)
    {
        textures[slot] = texture?.Backing as GLTexture;
        lastTextureApply = slot;
    }

    public void SetSamplerState(int slot, SamplerState state)
    {
        samplers[slot] = state;
    }

    public void SetVertexTextureSlot(int slot, Texture? texture)
    {
        vertexTextures[slot] = texture?.Backing as GLTexture;
        lastVertexTextureApply = slot;
    }

    public void SetVertexSamplerState(int slot, SamplerState state)
    {
        vertexSamplers[slot] = state;
    }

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

    public IShader? Shader
    {
        get => requested.Shader;
        set => requested.Shader = value;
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

    public unsafe void ApplyShader(IShader shader)
    {
        long spt = FrameProfiler.BeginDetail();
        // Set camera.
        if (cameraTag != uploadCameraTag)
        {
            cameraBufferIndex = (cameraBufferIndex + 1) % cameraBuffers.Length;
            var cameraBuffer = cameraBuffers[cameraBufferIndex];
            cameraBuffer.BeginStreaming();
            cameraBuffer.Data<CameraMatrices>(0) = matrices;
            cameraBuffer.EndStreaming(sizeof(CameraMatrices));
            uploadCameraTag = cameraTag;
            cameraBuffer.BindTo(8, 0, sizeof(CameraMatrices));
        }
        FrameProfiler.MarkDetail(ProfSlot.ApplyCameraUpload, ref spt);

        var gShader = (GLShader)shader;
        gShader.UseProgram(RenderTarget != null);
        FrameProfiler.MarkDetail(ProfSlot.ApplyShaderUse, ref spt);
        for (int i = 0; i < gShader.Textures.Length; i++)
        {
            var unit = gShader.Textures[i].Unit;
            var sampler = gShader.Textures[i].Sampler;
            if (unit >= 8)
            {
                unit -= 8;
                var t = vertexTextures[unit];
                if(t != null && !t.IsDisposed)
                    t.SetSamplerState(unit, vertexSamplers[sampler]);
            }
            else
            {
                var t = textures[unit];
                if (t != null && !t.IsDisposed)
                    t.SetSamplerState(unit, samplers[sampler]);
            }
        }
        FrameProfiler.MarkDetail(ProfSlot.ShaderSamplers, ref spt);
        applied.Shader = shader;
    }


    public void Apply()
    {
        long pt = FrameProfiler.BeginDetail();
        ApplyRenderTarget();

        var frontFaceReq = RenderTarget != null ? GL.GL_CW : GL.GL_CCW;
        if (frontFace != frontFaceReq)
        {
            GL.FrontFace(frontFaceReq);
            frontFace = frontFaceReq;
        }

        if (requested.Wireframe != applied.Wireframe && !GL.GLES)
        {
            GL.PolygonMode(GL.GL_FRONT_AND_BACK, requested.Wireframe ? GL.GL_LINE : GL.GL_FILL);
            applied.Wireframe = requested.Wireframe;
        }

        ApplyViewport();
        SetBlendMode(requested.BlendMode);
        if (requested.DepthRange != applied.DepthRange)
        {
            applied.DepthRange = requested.DepthRange;
            GL.DepthRange(requested.DepthRange.X, requested.DepthRange.Y);
        }

        if (requested.DepthFunction != applied.DepthFunction)
        {
            applied.DepthFunction = requested.DepthFunction;
            GL.DepthFunc(applied.DepthFunction.ToGL());
        }

        if (requested.DepthEnabled != applied.DepthEnabled)
        {
            if (requested.DepthEnabled)
                GL.Enable(GL.GL_DEPTH_TEST);
            else
                GL.Disable(GL.GL_DEPTH_TEST);
            applied.DepthEnabled = requested.DepthEnabled;
        }


        if (requested.CullEnabled != applied.CullEnabled)
        {
            if (requested.CullEnabled)
                GL.Enable(GL.GL_CULL_FACE);
            else
                GL.Disable(GL.GL_CULL_FACE);
            applied.CullEnabled = requested.CullEnabled;
        }

        if (requested.CullFaces != applied.CullFaces)
        {
            applied.CullFaces = requested.CullFaces;
            GL.CullFace(requested.CullFaces == CullFaces.Back ? GL.GL_BACK : GL.GL_FRONT);
        }

        if (requested.StencilEnabled != applied.StencilEnabled)
        {
            if (requested.StencilEnabled)
                GL.Enable(GL.GL_STENCIL_TEST);
            else
                GL.Disable(GL.GL_STENCIL_TEST);
            applied.StencilEnabled = requested.StencilEnabled;
        }

        if (requested.StencilEnabled && (
                requested.Stencil != applied.Stencil ||
                requested.StencilReference != applied.StencilReference
                ))
        {
            var s = requested.Stencil;
            GL.StencilFunc(stencilFuncs[(int)s.Function], (int)requested.StencilReference, s.Mask);
            GL.StencilOp(stencilOps[(int)s.Fail], stencilOps[(int)s.DepthFail], stencilOps[(int)s.Pass]);
            requested.Stencil = applied.Stencil;
            requested.StencilReference = applied.StencilReference;
        }

        if (requested.ColorWrite != applied.ColorWrite)
        {
            applied.ColorWrite = requested.ColorWrite;
            if (requested.ColorWrite)
            {
                GL.ColorMask(true, true, true, true);
            }
            else
            {
                GL.ColorMask(false, false, false, false);
            }
        }

        if (requested.DepthWrite != applied.DepthWrite)
        {
            GL.DepthMask(requested.DepthWrite);
            applied.DepthWrite = requested.DepthWrite;
        }

        ApplyScissor();

        if (requested.PolygonOffset != applied.PolygonOffset)
        {
            applied.PolygonOffset = requested.PolygonOffset;
            GL.PolygonOffset(requested.PolygonOffset.X, requested.PolygonOffset.Y);
        }

        FrameProfiler.MarkDetail(ProfSlot.ApplyState, ref pt);
        // Set texture state.
        // We check unit 0 every time as we use that
        // unit for modifying texture data.
        for (int i = 0; i <= lastTextureApply; i++)
        {
            var t = textures[i];
            if (t != null && !t.IsDisposed)
            {
                t.BindTo(i);
            }
            else
            {
                GLBind.BindTexture(i, GL.GL_TEXTURE_2D, 0);
            }
        }
        FrameProfiler.MarkDetail(ProfSlot.ApplyTextures, ref pt);
        // Don't check index 0 vertex texture (unit 8) if not needed.
        for (int i = 0; i < lastVertexTextureApply; i++)
        {
            var t = vertexTextures[i];
            if (t != null && !t.IsDisposed)
            {
                t.BindTo(i + 8);
            }
            else
            {
                GLBind.BindTexture(i + 8, GL.GL_TEXTURE_2D, 0);
            }
        }
        FrameProfiler.MarkDetail(ProfSlot.ApplyVertexTex, ref pt);
        lastTextureApply = 0;

        if (requested.Shader is GLShader sh)
        {
            ApplyShader(requested.Shader);
            FrameProfiler.MarkDetail(ProfSlot.ApplyShaderCall, ref pt);
            foreach (var unit in sh.UsedStorageBindings)
            {
                var st = RequestedStores[unit];
                if (st != BoundStores[unit] &&
                    st.Binding != null)
                {
                    st.Binding.BindCurrent(unit, st.Start, st.Length);
                    BoundStores[unit] = st;
                }
            }
            FrameProfiler.MarkDetail(ProfSlot.ApplyStorage, ref pt);
        }

    }

    public int ScreenHeight = 768;

    public void ApplyViewport()
    {
        var convVp = requested.Viewport;
        if (requested.RenderTarget == null)
        {
            convVp.Y = ScreenHeight - convVp.Y - convVp.Height;
        }
        if (convVp == applied.Viewport)
        {
            return;
        }

        GL.Viewport(convVp.X, convVp.Y, convVp.Width, convVp.Height);
        applied.Viewport = convVp;
        applied.ScissorRect = new Rectangle();
    }

    public void Set2DState(bool depth, bool cull)
    {
        if (depth != applied.DepthEnabled)
        {
            applied.DepthEnabled = depth;
            if(depth)
                GL.Enable(GL.GL_DEPTH_TEST);
            else
                GL.Disable(GL.GL_DEPTH_TEST);
        }

        if (cull == applied.CullEnabled)
        {
            return;
        }

        applied.CullEnabled = cull;
        if (cull)
            GL.Enable(GL.GL_CULL_FACE);
        else
            GL.Disable(GL.GL_CULL_FACE);
    }

    public void ApplyScissor()
    {
        if (requested.ScissorEnabled != applied.ScissorEnabled)
        {
            if (requested.ScissorEnabled) GL.Enable(GL.GL_SCISSOR_TEST);
            else GL.Disable(GL.GL_SCISSOR_TEST);
            applied.ScissorEnabled = requested.ScissorEnabled;
        }

        if (requested.ScissorEnabled)
        {
            var convVp = requested.ScissorRect;
            if (requested.RenderTarget == null)
            {
                convVp.Y = ScreenHeight - convVp.Y - convVp.Height;
            }
            if (convVp != applied.ScissorRect)
            {
                if (convVp.Width < 1) convVp.Width = 1;
                if (convVp.Height < 1) convVp.Height = 1;
                GL.Scissor(convVp.X, convVp.Y, convVp.Width, convVp.Height);
                applied.ScissorRect = convVp;
            }
        }
    }

    private static readonly int[] BlendTable =
    {
        0,
        GL.GL_ZERO,
        GL.GL_ONE,
        GL.GL_SRC_COLOR,
        GL.GL_ONE_MINUS_SRC_COLOR,
        GL.GL_SRC_ALPHA,
        GL.GL_ONE_MINUS_SRC_ALPHA,
        GL.GL_DST_ALPHA,
        GL.GL_ONE_MINUS_DST_ALPHA,
        GL.GL_DST_COLOR,
        GL.GL_ONE_MINUS_DST_COLOR,
        GL.GL_SRC_ALPHA_SATURATE
    };

    public void SetBlendMode(ushort mode)
    {
        if (mode != applied.BlendMode)
        {
            Graphics.BlendMode.Validate(mode);
            if (!applied.BlendEnabled && mode != Graphics.BlendMode.Opaque)
            {
                GL.Enable(GL.GL_BLEND);
                applied.BlendEnabled = true;
            }

            if (applied.BlendEnabled && mode == Graphics.BlendMode.Opaque)
            {
                GL.Disable(GL.GL_BLEND);
                applied.BlendEnabled = false;
            }

            GL.BlendFuncSeparate(BlendTable[(mode >> 8) & 0xFF],BlendTable[(mode & 0xFF)], GL.GL_ONE, GL.GL_ONE_MINUS_SRC_ALPHA);
            applied.BlendMode = mode;
        }
    }

    private int DepthBit => (applied.RenderTarget?.HasStencil ?? false)
        ? GL.GL_DEPTH_BUFFER_BIT | GL.GL_STENCIL_BUFFER_BIT
        : GL.GL_DEPTH_BUFFER_BIT;

    public void BeginFrame()
    {
        // no-op
    }

    void ApplyClearState()
    {
        ApplyRenderTarget();
        ApplyViewport();
        ApplyScissor();
        if (applied.DepthWrite != true)
        {
            GL.DepthMask(true);
            applied.DepthWrite = true;
        }
        if (applied.ColorWrite != true)
        {
            GL.ColorMask(true,true,true,true);
            applied.ColorWrite = true;
        }
    }

    public void ClearAll(Color4 clearColor)
    {
        if (applied.ClearColor != clearColor)
        {
            GL.ClearColor(clearColor.R, clearColor.G, clearColor.B, clearColor.A);
            applied.ClearColor = clearColor;
        }
        ApplyClearState();
        GL.Clear(GL.GL_COLOR_BUFFER_BIT | DepthBit);
    }

    public void ClearColorOnly(Color4 clearColor)
    {
        if (applied.ClearColor != clearColor)
        {
            GL.ClearColor(clearColor.R, clearColor.G, clearColor.B, clearColor.A);
            applied.ClearColor = clearColor;
        }
        ApplyClearState();
        GL.Clear(GL.GL_COLOR_BUFFER_BIT);
    }

    public void ClearDepth()
    {
        ApplyClearState();
        GL.Clear(DepthBit);
    }

    public void PrepareBlit(bool scissor)
    {
        applied.RenderTarget = null;
        if (!scissor && applied.ScissorEnabled)
        {
            applied.ScissorEnabled = false;
            GL.Disable(GL.GL_SCISSOR_TEST);
        }
    }

    public IRenderTarget? CurrentTarget => applied.RenderTarget;

    void ApplyRenderTarget()
    {
        if (applied.RenderTarget != requested.RenderTarget)
        {
            applied.RenderTarget = requested.RenderTarget;
            if (requested.RenderTarget != null)
            {
                ((GLRenderTarget)requested.RenderTarget).BindFramebuffer();
            }
            else
            {
                GL.BindFramebuffer(GL.GL_FRAMEBUFFER, GL.ScreenFramebuffer);
            }
        }
    }

    public bool HasFeature(GraphicsFeature feature) => feature switch
    {
        GraphicsFeature.Anisotropy => GL.Extensions.Anisotropy,
        GraphicsFeature.DebugInfo => GL.Extensions.DebugInfo,
        GraphicsFeature.LargeStorageBuffers => SSBO,
        GraphicsFeature.S3TC => GL.Extensions.S3TC,
        GraphicsFeature.ETC2 => GL.Extensions.ETC2,
        GraphicsFeature.GLES => GL.GLES,
        _ => false
    };


    public string GetRenderer() => renderName;

    public void MakeCurrent(IntPtr sdlWindow)
    {
        if (ExternalWindow)
        {
            ScreenHeight = FixedScreenHeight;
            return;
        }
        if (SDL3.Supported)
            SDL3.SDL_GL_MakeCurrent(sdlWindow, glContext);
        else
            SDL2.SDL_GL_MakeCurrent(sdlWindow, glContext);
        ScreenHeight = GetDrawableSize(sdlWindow).Y;
    }

    public unsafe Image SwapAndTakeScreenshot(IntPtr sdlWindow, bool vsync, bool fullscreen)
    {
        var sz = GetDrawableSize(sdlWindow);
        var colordata = new Bgra8[sz.X * sz.Y];
        fixed (Bgra8* ptr = colordata)
        {
            if (GL.GLES)
            {
                // GL_BACK is not a valid read buffer for an FBO and BGRA readback is not guaranteed on ES
                GL.ReadPixels(0, 0, sz.X, sz.Y, GL.GL_RGBA, GL.GL_UNSIGNED_BYTE, (IntPtr)ptr);
                var raw = (byte*)ptr;
                for (int i = 0; i < colordata.Length; i++)
                {
                    var r = raw[i * 4];
                    raw[i * 4] = raw[i * 4 + 2];
                    raw[i * 4 + 2] = r;
                    raw[i * 4 + 3] = 0xFF;
                }
            }
            else
            {
                GL.ReadBuffer(GL.GL_BACK);
                GL.ReadPixels(0, 0, sz.X, sz.Y, GL.GL_BGRA, GL.GL_UNSIGNED_BYTE, (IntPtr)ptr);
                for (int i = 0; i < colordata.Length; i++)
                {
                    colordata[i].A = 0xFF;
                }
            }
        }

        var buffer = new byte[sz.X * sz.Y * 4];
        var flipped = MemoryMarshal.Cast<byte, Bgra8>(buffer.AsSpan());
        for (var i = 0; i < sz.Y; i++)
        {
            var dst = flipped.Slice(i * sz.X, sz.X);
            var src = colordata.AsSpan((sz.Y - 1 - i) * sz.X, sz.X);
            src.CopyTo(dst);
        }
        SwapWindow(sdlWindow, vsync, fullscreen);
        return new Image()
            { Alpha = false, Data = buffer, Format = SurfaceFormat.Bgra8, Width = sz.X, Height = sz.Y };
    }

    public void SwapWindow(IntPtr sdlWindow, bool vsync, bool fullscreen)
    {
        if (ExternalWindow)
        {
            // The platform layer (UIKitGame) presents the EAGL drawable after the frame
            ScreenHeight = FixedScreenHeight;
            return;
        }
        ScreenHeight = GetDrawableSize(sdlWindow).Y;
        GLSwap.SwapWindow(sdlWindow, vsync, fullscreen);
        if (GL.FrameHadErrors()) //If there was a GL error, track it down.
            GL.ErrorChecking = true;
    }

    public Point GetDrawableSize(IntPtr sdlWindow)
    {
        if (ExternalWindow)
        {
            return new Point(FixedScreenWidth, FixedScreenHeight);
        }
        if (SDL3.Supported)
        {
            SDL3.SDL_GetWindowSizeInPixels(sdlWindow, out  var width, out var height);
            return new Point(width, height);
        }
        else
        {
            SDL2.SDL_GL_GetDrawableSize(sdlWindow, out  var width, out var height);
            return new Point(width, height);
        }
    }

    public void DrawNoVertexBuffer(PrimitiveTypes type, int primitiveCount)
    {
        Apply();
        GLBind.VertexArray(NullVAO);
        GL.DrawArrays(type.GLType(), 0, type.GetArrayLength(primitiveCount));
    }

    public void EnablePipelineCaching(string cachePath)
    {
        // Does nothing
    }

    public IShader CreateShader(ReadOnlySpan<byte> program) =>
        new GLShader(this, program);

    public IElementBuffer CreateElementBuffer(int count, bool isDynamic = false) =>
        new GLElementBuffer(this, count, isDynamic);

    public IVertexBuffer CreateVertexBuffer(IVertexType type, int length, bool isStream = false) =>
        new GLVertexBuffer(this, type, length, isStream);

    public IInstanceBuffer CreateInstanceBuffer(IVertexBuffer parent, IVertexType type, int length) =>
        new GLInstanceBuffer(this, (GLVertexBuffer)parent, type, length);

    public IDepthBuffer CreateDepthBuffer(int width, int height, bool stencil) =>
        new GLDepthBuffer(width, height, stencil);

    public ITexture2D CreateTextureForRenderTarget(int width, int height, int levelCount, SurfaceFormat format)
        => new GLTexture2D(this, width, height, levelCount, format);

    public ITexture2D CreateTexture2D(int width, int height, int levelCount, SurfaceFormat format) =>
        new GLTexture2D(this, width, height, levelCount, format);

    public ITextureCube CreateTextureCube(int size, int levelCount, SurfaceFormat format) =>
        new GLTextureCube(this, size, levelCount, format);

    public IRenderTarget2D CreateRenderTarget2D(ITexture2D texture, IDepthBuffer? buffer) =>
        new GLRenderTarget2D(this, (GLTexture2D)texture, buffer as GLDepthBuffer);

    public IMultisampleTarget CreateMultisampleTarget(int width, int height, int samples)
        => new GLMultisampleTarget(this, width, height, samples);

    public IStorageBuffer CreateStorageBuffer(int size, int stride)
        => SSBO
            ? new GLStorageBuffer(size, stride, this)
            : new GLUniformStorageBuffer(size, stride, this);

    public ushort BlendMode
    {
        get => requested.BlendMode;
        set => requested.BlendMode = value;
    }

    public bool DepthEnabled
    {
        get => requested.DepthEnabled;
        set => requested.DepthEnabled = value;
    }

    public bool CullEnabled
    {
        get => requested.CullEnabled;
        set => requested.CullEnabled = value;
    }

    public bool StencilEnabled
    {
        get => requested.StencilEnabled;
        set => requested.StencilEnabled = value;
    }

    public bool ColorWrite
    {
        get => requested.ColorWrite;
        set => requested.ColorWrite = value;
    }

    public bool DepthWrite
    {
        get => requested.DepthWrite;
        set => requested.DepthWrite = value;
    }

    public Vector2 DepthRange
    {
        get => requested.DepthRange;
        set => requested.DepthRange = value;
    }

    public Vector2 PolygonOffset
    {
        get => requested.PolygonOffset;
        set => requested.PolygonOffset = value;
    }

    public StencilTest Stencil
    {
        get => requested.Stencil;
        set => requested.Stencil = value;
    }

    public int StencilReference
    {
        get => requested.StencilReference;
        set => requested.StencilReference = value;
    }

    public DepthFunction DepthFunction
    {
        get => requested.DepthFunction;
        set => requested.DepthFunction = value;
    }

    public CullFaces CullFaces
    {
        get => requested.CullFaces;
        set => requested.CullFaces = value;
    }

    public bool Wireframe
    {
        get => requested.Wireframe;
        set => requested.Wireframe = value;
    }

    public Rectangle ScissorRect
    {
        get => requested.ScissorRect;
        set => requested.ScissorRect = value;
    }

    public Rectangle Viewport
    {
        get => requested.Viewport;
        set => requested.Viewport = value;
    }

    public bool ScissorEnabled
    {
        get => requested.ScissorEnabled;
        set => requested.ScissorEnabled = value;
    }

    public IRenderTarget? RenderTarget
    {
        get => requested.RenderTarget;
        set => requested.RenderTarget = value;
    }

    public void Dispose()
    {
    }
}
