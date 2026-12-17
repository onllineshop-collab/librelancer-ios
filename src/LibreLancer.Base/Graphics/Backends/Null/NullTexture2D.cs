using System;
using System.Threading.Tasks;

namespace LibreLancer.Graphics.Backends.Null;

internal class NullTexture2D : NullTexture, ITexture2D
{
    public NullTexture2D(int width, int height, SurfaceFormat format, int levelCount) : base(format, levelCount, width * height * 4)
    {
    }

    public int Width { get; set; }
    public int Height { get; set; }

    public Task<byte[]> GetDataAsync() => Task.FromResult<byte[]>([]);

    public void GetData<T>(T[] data) where T : struct
    {
    }

    public void SetData(int level, Rectangle? rect, ReadOnlySpan<byte> data)
    {
    }
}
