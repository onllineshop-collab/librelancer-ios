using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using static LibreLancer.SDL3.SDL_GPUBlendFactor;
using static LibreLancer.SDL3.SDL_GPUCullMode;
namespace LibreLancer.Graphics.Backends.SDLGPU;

[StructLayout(LayoutKind.Sequential, Size = 32)]
struct PipelineKey : IEquatable<PipelineKey>
{
    public uint Packed;
    public uint VertexInput; // object id
    public uint Shader; // object id
    // Render Target Info
    public SDL3.SDL_GPUTextureFormat TargetFormat;
    // Blend/Cull/Stencil etc.
    public StencilTest Stencil;
    public Vector2 PolygonOffset;
    public uint MSAAMode; // 0/1/2/3

    // Bits 0-2
    public PrimitiveTypes PrimitiveType
    {
        get => (PrimitiveTypes)(Packed & 0x7);
        set => Packed = (Packed & 0xFFFFFFF8) | (uint)value;
    }

    // Bits 3-4
    public DepthStencilType DepthStencil
    {
        get => (DepthStencilType)((Packed >> 3) & 0x3);
        set
        {
            uint v = ((uint)value & 0x3) << 3;
            Packed = (Packed & 0xFFFFFFE7) | v;
        }
    }

    public bool DepthEnabled
    {
        get => MathHelper.GetFlag(Packed, 5);
        set => MathHelper.SetFlag(ref Packed, 5, value);
    }

    public bool CullEnabled
    {
        get => MathHelper.GetFlag(Packed, 6);
        set => MathHelper.SetFlag(ref Packed, 6, value);
    }
    public bool StencilEnabled
    {
        get => MathHelper.GetFlag(Packed, 7);
        set => MathHelper.SetFlag(ref Packed, 7, value);
    }
    public bool ColorWrite
    {
        get => MathHelper.GetFlag(Packed, 8);
        set => MathHelper.SetFlag(ref Packed, 8, value);
    }
    public bool DepthWrite
    {
        get => MathHelper.GetFlag(Packed, 9);
        set => MathHelper.SetFlag(ref Packed, 9, value);
    }

    public CullFaces CullFaces
    {
        get => MathHelper.GetFlag(Packed, 10) ? CullFaces.Front : CullFaces.Back;
        set => MathHelper.SetFlag(ref Packed, 10, value == CullFaces.Front);
    }

    public bool Wireframe
    {
        get => MathHelper.GetFlag(Packed, 11);
        set => MathHelper.SetFlag(ref Packed, 11, value);
    }

    // Bits 12+13
    public DepthFunction DepthFunction
    {
        get => (DepthFunction)((Packed >> 12) & 0x3);
        set
        {
            var val = ((uint)value) << 12;
            Packed = (Packed & 0xFFFFCFFF) | val;
        }
    }

    public ushort Blend
    {
        get => (ushort)((Packed >> 16) & 0xFFFF);
        set => Packed = ((uint)value << 16) | (Packed & 0xFFFF);
    }

    private static readonly SDL3.SDL_GPUBlendFactor[] BlendTable =
    [
        0,
        SDL_GPU_BLENDFACTOR_ZERO,
        SDL_GPU_BLENDFACTOR_ONE,
        SDL_GPU_BLENDFACTOR_SRC_COLOR,
        SDL_GPU_BLENDFACTOR_ONE_MINUS_SRC_COLOR,
        SDL_GPU_BLENDFACTOR_SRC_ALPHA,
        SDL_GPU_BLENDFACTOR_ONE_MINUS_SRC_ALPHA,
        SDL_GPU_BLENDFACTOR_DST_ALPHA,
        SDL_GPU_BLENDFACTOR_ONE_MINUS_DST_ALPHA,
        SDL_GPU_BLENDFACTOR_DST_COLOR,
        SDL_GPU_BLENDFACTOR_ONE_MINUS_DST_COLOR,
        SDL_GPU_BLENDFACTOR_SRC_ALPHA_SATURATE
    ];

    public unsafe IntPtr CreatePipeline(SDLRenderContext ctx,
        VertexInputDescription? vertexInput,
        SDLShader shader)
    {
        if ((vertexInput?.ID ?? 0) != VertexInput ||
            Shader != shader.ID)
        {
            throw new InvalidOperationException(
                "CreatePipeline() must be called with the matching objects");
        }
        SDL3.SDL_GPUGraphicsPipelineCreateInfo info = new();
        info.vertex_shader = shader.VertexShader;
        info.fragment_shader = shader.FragmentShader;
        if (vertexInput != null)
        {
            info.vertex_input_state = vertexInput.VertexInputState;
        }

        if (ctx.IsDebug)
        {
            uint providedMask = 0;
            for (int i = 0; i < info.vertex_input_state.num_vertex_attributes; i++)
            {
                providedMask |= (1U << (int)info.vertex_input_state.vertex_attributes[i].location);
            }
            uint missingBits = shader.InputMask & ~providedMask;
            if (missingBits != 0)
            {
                var builder = new StringBuilder();
                for (int i = 0; i < 31; i++)
                {
                    if ((missingBits & (1U << i)) != 0)
                        builder.Append(i).Append(".");
                }
                throw new Exception($"Shader missing expected inputs: {builder}");
            }
        }

        info.primitive_type = ((PrimitiveTypes)PrimitiveType).ToSDL();
        var stencil = new SDL3.SDL_GPUStencilOpState()
        {
            compare_op = Stencil.Function.ToSDL(),
            depth_fail_op = Stencil.DepthFail.ToSDL(),
            fail_op = Stencil.Fail.ToSDL(),
            pass_op = Stencil.Pass.ToSDL()
        };
        info.depth_stencil_state = new()
        {
            compare_op = DepthFunction.ToSDL(),
            compare_mask = Stencil.Mask,
            write_mask = Stencil.Mask,
            back_stencil_state = stencil,
            front_stencil_state = stencil,
            enable_stencil_test = StencilEnabled,
            enable_depth_test = DepthEnabled,
            enable_depth_write = DepthWrite && DepthEnabled
        };
        SDL3.SDL_GPUColorTargetDescription colorTarget = new()
        {
            format = TargetFormat
        };
        if (Blend == BlendMode.Opaque)
        {
            colorTarget.blend_state = new() { enable_color_write_mask = !ColorWrite };
        }
        else
        {
            colorTarget.blend_state = new()
            {
                enable_blend = true,
                enable_color_write_mask = !ColorWrite,
                color_blend_op = SDL3.SDL_GPUBlendOp.SDL_GPU_BLENDOP_ADD,
                alpha_blend_op = SDL3.SDL_GPUBlendOp.SDL_GPU_BLENDOP_ADD,
                src_color_blendfactor = BlendTable[(Blend >> 8) & 0xFF],
                dst_color_blendfactor = BlendTable[Blend & 0xFF],
                src_alpha_blendfactor = SDL_GPU_BLENDFACTOR_ONE,
                dst_alpha_blendfactor = SDL_GPU_BLENDFACTOR_ONE_MINUS_SRC_ALPHA,
            };
        }
        info.rasterizer_state = new()
        {
            cull_mode = CullEnabled
                ? (CullFaces == CullFaces.Front ? SDL_GPU_CULLMODE_FRONT :SDL_GPU_CULLMODE_BACK)
                : SDL_GPU_CULLMODE_NONE,
            fill_mode = Wireframe ? SDL3.SDL_GPUFillMode.SDL_GPU_FILLMODE_LINE : SDL3.SDL_GPUFillMode.SDL_GPU_FILLMODE_FILL,
            depth_bias_clamp = 0,
            depth_bias_constant_factor = PolygonOffset.X,
            depth_bias_slope_factor = PolygonOffset.Y,
            enable_depth_bias = true,
            enable_depth_clip = true,
            front_face = SDL3.SDL_GPUFrontFace.SDL_GPU_FRONTFACE_COUNTER_CLOCKWISE
        };
        var ds = (DepthStencilType)DepthStencil;
        info.target_info = new()
        {
            color_target_descriptions = &colorTarget,
            has_depth_stencil_target = ds != DepthStencilType.None,
            num_color_targets = 1,
            depth_stencil_format = ds switch
            {
                DepthStencilType.None => 0,
                DepthStencilType.Depth => ctx.DepthFormat,
                DepthStencilType.DepthStencil => ctx.DepthStencilFormat,
                _ => throw new ArgumentOutOfRangeException()
            },
        };
        info.multisample_state = new()
        {
            sample_count = (SDL3.SDL_GPUSampleCount)MSAAMode
        };
        info.props = 0;
        var pipeline = SDL3.SDL_CreateGPUGraphicsPipeline(ctx.Device, info);
        if (pipeline == IntPtr.Zero)
        {
            if (ctx.IsDebug)
                SDLRenderContext.WarnSDL("SDL_CreateGPUGraphicsPipeline failed.");
            else
                throw SDLRenderContext.CreateException("SDL_CreateGPUGraphicsPipeline failed. Use env var librelancer_debuggpu=1 to diagnose.");
        }
        return pipeline;
    }

    public bool Equals(ref PipelineKey other)
    {
        var spanA = MemoryMarshal.Cast<PipelineKey, byte>(
            MemoryMarshal.CreateSpan(ref this, 1));
        var spanB = MemoryMarshal.Cast<PipelineKey, byte>(
            MemoryMarshal.CreateSpan(ref other, 1));
        return spanA.SequenceEqual(spanB);
    }

    public bool Equals(PipelineKey other)
    {
        return Equals(ref other);
    }

    public override bool Equals(object? obj)
    {
        return obj is PipelineKey other && Equals(other);
    }

    // XXHash3 specialised to operate on fixed-width 32 bytes
    const ulong DefaultSecretUInt64_0 = 0xBE4BA423396CFEB8;
    const ulong DefaultSecretUInt64_1 = 0x1CAD21F72C81017C;
    const ulong DefaultSecretUInt64_2 = 0xDB979083E96DD4DE;
    const ulong DefaultSecretUInt64_3 = 0x1F67B3B7A4A44072;

    private const ulong Prime64_1 = 0x9E3779B185EBCA87UL;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static ulong Mix16Bytes(ulong source1, ulong source2, ulong secretLow, ulong secretHigh)
    {
        ulong upper = Math.BigMul(source1 ^ secretLow, source2 ^ secretHigh, out ulong lower);
        return lower ^ upper;
    }

    public override unsafe int GetHashCode()
    {
        if (sizeof(PipelineKey) != 32)
            throw new Exception("Sizeof gone wrong");
        var spanA = MemoryMarshal.Cast<PipelineKey, ulong>(
            MemoryMarshal.CreateSpan(ref this, 1));
        ulong hash = unchecked(32U * Prime64_1);
        hash += Mix16Bytes(spanA[0], spanA[1], DefaultSecretUInt64_0, DefaultSecretUInt64_1);
        hash += Mix16Bytes(spanA[2], spanA[3], DefaultSecretUInt64_2, DefaultSecretUInt64_3);
        hash ^= hash >> 37;
        hash *= 0x165667919E3779F9;
        hash ^= hash >> 32;
        return (int)((uint)hash);
    }

    public static bool operator ==(PipelineKey left, PipelineKey right)
    {
        return left.Equals(ref right);
    }

    public static bool operator !=(PipelineKey left, PipelineKey right)
    {
        return !left.Equals(ref right);
    }
}
