
using System;

namespace LibreLancer.Graphics.Backends;

public interface ITextureCube : ITexture
{
    int Size { get; }
    void SetData(CubeMapFace face, int level, Rectangle? rect, ReadOnlySpan<byte> data);
}
