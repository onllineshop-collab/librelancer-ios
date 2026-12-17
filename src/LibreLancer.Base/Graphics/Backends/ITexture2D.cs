using System;
using System.Threading.Tasks;

namespace LibreLancer.Graphics.Backends;

public interface ITexture2D : ITexture
{
    int Width { get; }
    int Height { get; }
    Task<byte[]> GetDataAsync();
    void GetData<T>(T[] data) where T : struct;
    void SetData(int level, Rectangle? rect, ReadOnlySpan<byte> data);
}
