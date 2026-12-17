
using System;

namespace LibreLancer.Graphics.Backends.Null;

internal class NullTextureCube : NullTexture, ITextureCube
{
    public NullTextureCube(int size, SurfaceFormat format, int levelCount, int estimatedTextureMemory) : base(format, levelCount, estimatedTextureMemory)
    {
        Size = size;
    }

    public int Size { get; set;  }
    public unsafe void SetData(CubeMapFace face, int level, Rectangle? rect, ReadOnlySpan<byte> data)
    {
    }
}
