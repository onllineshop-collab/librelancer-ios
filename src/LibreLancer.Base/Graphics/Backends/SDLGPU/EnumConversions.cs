using System;

using static LibreLancer.SDL3.SDL_GPUTextureFormat;
using static LibreLancer.SDL3.SDL_GPUStencilOp;
using static LibreLancer.SDL3.SDL_GPUCompareOp;

namespace LibreLancer.Graphics.Backends.SDLGPU;

static class EnumConversions
{
    public static SDL3.SDL_GPUPrimitiveType ToSDL(this PrimitiveTypes type) => type switch
    {
        PrimitiveTypes.TriangleList => SDL3.SDL_GPUPrimitiveType.SDL_GPU_PRIMITIVETYPE_TRIANGLELIST,
        PrimitiveTypes.TriangleStrip => SDL3.SDL_GPUPrimitiveType.SDL_GPU_PRIMITIVETYPE_TRIANGLESTRIP,
        PrimitiveTypes.LineList => SDL3.SDL_GPUPrimitiveType.SDL_GPU_PRIMITIVETYPE_LINELIST,
        PrimitiveTypes.LineStrip => SDL3.SDL_GPUPrimitiveType.SDL_GPU_PRIMITIVETYPE_LINESTRIP,
        PrimitiveTypes.Points => SDL3.SDL_GPUPrimitiveType.SDL_GPU_PRIMITIVETYPE_POINTLIST,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
    };

    public static SDL3.SDL_GPUTextureFormat ToSDL(this SurfaceFormat format, SDLRenderContext ctx) => format switch
    {
        SurfaceFormat.Bgra8 => SDL_GPU_TEXTUREFORMAT_B8G8R8A8_UNORM,
        SurfaceFormat.Bgr565 => SDL_GPU_TEXTUREFORMAT_B5G6R5_UNORM,
        SurfaceFormat.Bgra5551 => SDL_GPU_TEXTUREFORMAT_B5G5R5A1_UNORM,
        SurfaceFormat.Bgra4444 => SDL_GPU_TEXTUREFORMAT_B4G4R4A4_UNORM,
        SurfaceFormat.Dxt1 => SDL_GPU_TEXTUREFORMAT_BC1_RGBA_UNORM,
        SurfaceFormat.Dxt3 => SDL_GPU_TEXTUREFORMAT_BC2_RGBA_UNORM,
        SurfaceFormat.Dxt5 => SDL_GPU_TEXTUREFORMAT_BC3_RGBA_UNORM,
        SurfaceFormat.Rgtc1 => SDL_GPU_TEXTUREFORMAT_BC4_R_UNORM,
        SurfaceFormat.Rgtc2 => SDL_GPU_TEXTUREFORMAT_BC5_RG_UNORM,
        SurfaceFormat.NormalizedByte2 => SDL_GPU_TEXTUREFORMAT_R8G8_UNORM,
        SurfaceFormat.NormalizedByte4 => SDL_GPU_TEXTUREFORMAT_R8G8B8A8_UNORM,
        SurfaceFormat.Rgba1010102 => SDL_GPU_TEXTUREFORMAT_R10G10B10A2_UNORM,
        SurfaceFormat.Rg32 => SDL_GPU_TEXTUREFORMAT_R32G32_INT,
        SurfaceFormat.Rgba64 => SDL_GPU_TEXTUREFORMAT_R16G16B16A16_UNORM,
        SurfaceFormat.R8 => SDL_GPU_TEXTUREFORMAT_R8_UNORM,
        SurfaceFormat.Single => SDL_GPU_TEXTUREFORMAT_R32_FLOAT,
        SurfaceFormat.Vector2 => SDL_GPU_TEXTUREFORMAT_R32G32_FLOAT,
        SurfaceFormat.Vector4 => SDL_GPU_TEXTUREFORMAT_R32G32B32A32_FLOAT,
        SurfaceFormat.Depth => ctx.DepthFormat,
        _ => throw new ArgumentOutOfRangeException(nameof(format), format, null)
    };

    public static SDL3.SDL_GPUStencilOp ToSDL(this StencilOperation op) => op switch
    {
        StencilOperation.Keep => SDL_GPU_STENCILOP_KEEP,
        StencilOperation.Zero => SDL_GPU_STENCILOP_ZERO,
        StencilOperation.Replace => SDL_GPU_STENCILOP_REPLACE,
        StencilOperation.Incr => SDL_GPU_STENCILOP_INCREMENT_AND_CLAMP,
        StencilOperation.IncrWrap => SDL_GPU_STENCILOP_INCREMENT_AND_WRAP,
        StencilOperation.Decr => SDL_GPU_STENCILOP_DECREMENT_AND_CLAMP,
        StencilOperation.DecrWrap => SDL_GPU_STENCILOP_DECREMENT_AND_WRAP,
        StencilOperation.Invert => SDL_GPU_STENCILOP_INVERT,
        _ => throw new ArgumentOutOfRangeException(nameof(op), op, null)
    };

    public static SDL3.SDL_GPUCompareOp ToSDL(this DepthFunction func) => func switch
    {
        DepthFunction.Less => SDL_GPU_COMPAREOP_LESS,
        DepthFunction.LessEqual => SDL_GPU_COMPAREOP_LESS_OR_EQUAL,
        DepthFunction.Always => SDL_GPU_COMPAREOP_ALWAYS,
        _ => throw new ArgumentOutOfRangeException(nameof(func), func, null)
    };

    public static SDL3.SDL_GPUCompareOp ToSDL(this StencilFunction func) => func switch
    {
        StencilFunction.Never => SDL_GPU_COMPAREOP_NEVER,
        StencilFunction.Less => SDL_GPU_COMPAREOP_LESS,
        StencilFunction.LessEqual => SDL_GPU_COMPAREOP_LESS_OR_EQUAL,
        StencilFunction.Greater => SDL_GPU_COMPAREOP_GREATER,
        StencilFunction.GreaterEqual => SDL_GPU_COMPAREOP_GREATER_OR_EQUAL,
        StencilFunction.Equal => SDL_GPU_COMPAREOP_EQUAL,
        StencilFunction.NotEqual => SDL_GPU_COMPAREOP_NOT_EQUAL,
        StencilFunction.Always => SDL_GPU_COMPAREOP_ALWAYS,
        _ => throw new ArgumentOutOfRangeException(nameof(func), func, null)
    };

    public static SDL3.SDL_GPUSamplerAddressMode ToSDL(this WrapMode wrap) => wrap switch
    {
        WrapMode.ClampToEdge => SDL3.SDL_GPUSamplerAddressMode.SDL_GPU_SAMPLERADDRESSMODE_CLAMP_TO_EDGE,
        WrapMode.MirroredRepeat => SDL3.SDL_GPUSamplerAddressMode.SDL_GPU_SAMPLERADDRESSMODE_MIRRORED_REPEAT,
        WrapMode.Repeat => SDL3.SDL_GPUSamplerAddressMode.SDL_GPU_SAMPLERADDRESSMODE_REPEAT,
        _ => throw new ArgumentOutOfRangeException(nameof(wrap), wrap, null)
    };

    public static SDL3.SDL_GPUFilter ToSDLMin(this TextureFiltering filter) => filter switch
    {
        TextureFiltering.Trilinear => SDL3.SDL_GPUFilter.SDL_GPU_FILTER_LINEAR,
        TextureFiltering.Bilinear => SDL3.SDL_GPUFilter.SDL_GPU_FILTER_LINEAR,
        TextureFiltering.Linear => SDL3.SDL_GPUFilter.SDL_GPU_FILTER_LINEAR,
        TextureFiltering.Nearest => SDL3.SDL_GPUFilter.SDL_GPU_FILTER_NEAREST,
        TextureFiltering.Anisotropic => SDL3.SDL_GPUFilter.SDL_GPU_FILTER_LINEAR,
        _ => throw new ArgumentOutOfRangeException(nameof(filter), filter, null)
    };

    public static SDL3.SDL_GPUFilter ToSDLMag(this TextureFiltering filter) =>
        filter == TextureFiltering.Nearest
            ? SDL3.SDL_GPUFilter.SDL_GPU_FILTER_NEAREST
            : SDL3.SDL_GPUFilter.SDL_GPU_FILTER_LINEAR;

    public static SDL3.SDL_GPUSamplerMipmapMode ToSDLMip(this TextureFiltering filter) => filter switch
    {
        TextureFiltering.Trilinear => SDL3.SDL_GPUSamplerMipmapMode.SDL_GPU_SAMPLERMIPMAPMODE_LINEAR,
        TextureFiltering.Bilinear => SDL3.SDL_GPUSamplerMipmapMode.SDL_GPU_SAMPLERMIPMAPMODE_NEAREST,
        TextureFiltering.Linear => SDL3.SDL_GPUSamplerMipmapMode.SDL_GPU_SAMPLERMIPMAPMODE_LINEAR,
        TextureFiltering.Nearest => SDL3.SDL_GPUSamplerMipmapMode.SDL_GPU_SAMPLERMIPMAPMODE_NEAREST,
        TextureFiltering.Anisotropic => SDL3.SDL_GPUSamplerMipmapMode.SDL_GPU_SAMPLERMIPMAPMODE_LINEAR,
        _ => throw new ArgumentOutOfRangeException(nameof(filter), filter, null)
    };
}
