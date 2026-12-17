using System;

namespace LibreLancer.Graphics.Backends.SDLGPU;

class SDLTextureCube : SDLTexture, ITextureCube
{
    public override IntPtr Texture { get; }
    public int Size { get; }

    public SDL3.SDL_GPUTextureFormat SDLFormat;
    private SDLRenderContext ctx;

    public SDLTextureCube(SDLRenderContext rc, int size, int levelCount, SurfaceFormat format)
    {
        Size = size;
        Format = format;
        LevelCount = levelCount;
        ctx = rc;
        SDLFormat = format.ToSDL(rc);
        SDL3.SDL_GPUTextureCreateInfo info = new()
        {
            type = SDL3.SDL_GPUTextureType.SDL_GPU_TEXTURETYPE_CUBE,
            format = SDLFormat,
            width = (uint)size,
            height = (uint)size,
            layer_count_or_depth = 6,
            num_levels = (uint)levelCount,
            props = 0,
            sample_count = SDL3.SDL_GPUSampleCount.SDL_GPU_SAMPLECOUNT_1,
            usage = SDL3.SDL_GPUTextureUsageFlags.SDL_GPU_TEXTUREUSAGE_SAMPLER
        };
        Texture = SDL3.SDL_CreateGPUTexture(rc.Device, info);
    }


    public void SetData(CubeMapFace face, int level, Rectangle? rect, ReadOnlySpan<byte> data)
    {
        if (level >= LevelCount)
            throw new ArgumentOutOfRangeException(nameof(level));
        Rectangle r;
        if (rect == null)
        {
            GetMipSize(level, Size, Size, out var w, out var h);
            r = new(0, 0, w, h);
        }
        else
        {
            r = rect.Value;
        }
        ctx.SetTextureData(Texture, SDLFormat, r.X, r.Y, 0, r.Width, r.Height, 1, (int)face, level, data, false);
    }


    public override void Dispose()
    {
        if (!IsDisposed)
        {
            ctx.FreeTexture(this);
            SDL3.SDL_ReleaseGPUTexture(ctx.Device, Texture);
            IsDisposed = true;
        }
    }

}
