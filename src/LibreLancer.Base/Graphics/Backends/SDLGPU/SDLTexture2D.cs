using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace LibreLancer.Graphics.Backends.SDLGPU;

class SDLTexture2D : SDLTexture, ITexture2D
{
    public int Width { get; }
    public int Height { get; }

    public override IntPtr Texture { get; }

    private SDLRenderContext ctx;
    public SDL3.SDL_GPUTextureFormat SDLFormat;

    public SDLTexture2D(SDLRenderContext rc, int width, int height, int levelCount, SurfaceFormat format,
        SDL3.SDL_GPUTextureUsageFlags usage, SDL3.SDL_GPUSampleCount samples = SDL3.SDL_GPUSampleCount.SDL_GPU_SAMPLECOUNT_1)
    {
        Width = width;
        Height = height;
        Format = format;
        LevelCount = levelCount;
        ctx = rc;
        SDLFormat = format.ToSDL(rc);
        SDL3.SDL_GPUTextureCreateInfo info = new()
        {
            type = SDL3.SDL_GPUTextureType.SDL_GPU_TEXTURETYPE_2D,
            format = SDLFormat,
            width = (uint)width,
            height = (uint)height,
            layer_count_or_depth = 1,
            num_levels = (uint)levelCount,
            props = 0,
            sample_count = samples,
            usage = usage
        };
        Texture = SDL3.SDL_CreateGPUTexture(rc.Device, info);
    }

    public Task<byte[]> GetDataAsync()
    {
        // TODO : Make this asynchronous with its own transfer buffer
        var sz = Width * Height * Format.GetSizeEstimate();
        return ctx.GetTextureDataAsync(Texture, 0, 0, Width, Height, 0, 0, sz);
    }

    public void GetData<T>(T[] data) where T : struct
    {
        var span = MemoryMarshal.Cast<T, byte>(data.AsSpan());
        ctx.GetTextureData(Texture, 0, 0, 0, Width, Height, 0, 0, 0, span);
    }

    public void SetData(int level, Rectangle? rect, ReadOnlySpan<byte> data)
    {
        if (level >= LevelCount)
            throw new ArgumentOutOfRangeException(nameof(level));
        Rectangle r;
        if (rect == null)
        {
            GetMipSize(level, Width, Height, out var w, out var h);
            r = new(0, 0, w, h);
        }
        else
        {
            r = rect.Value;
        }
        ctx.SetTextureData(Texture, SDLFormat, r.X, r.Y, 0, r.Width, r.Height, 1, 0, level, data, false);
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
