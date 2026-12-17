using System;

namespace LibreLancer.Graphics.Backends.Null;

internal class NullElementBuffer : IElementBuffer
{
    public void Dispose()
    {
    }

    public NullElementBuffer(int size) => IndexCount = size;

    public int IndexCount { get; set; }

    public void SetData(ReadOnlySpan<ushort> data, SetOption discard, int start)
    {
    }


    public void Expand(int newSize)
    {
        IndexCount = newSize;
    }
}
