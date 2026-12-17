using System;

namespace LibreLancer.Graphics.Backends.SDLGPU;

abstract class SDLTexture : ITexture
{
    public abstract IntPtr Texture { get; }

    public SurfaceFormat Format { get; protected set; }

    public int LevelCount { get; protected set; }

    public bool IsDisposed { get; protected set; }

    public abstract void Dispose();

    protected static void GetMipSize(int level, int inWidth, int inHeight, out int width, out int height)
    {
        width = inWidth;
        height = inHeight;
        int i = 0;
        while (i < level) {
            width /= 2;
            if (width < 1) width = 1;
            height /= 2;
            if (height < 1) height = 1;
            i++;
        }
    }
}
