using System;
using System.Numerics;

namespace LibreLancer.Graphics.Backends.Null;

internal class NullShader : IShader
{
    public void SetUniformBlock<T>(int index, ref T data,  bool forceUpdate) where T : unmanaged
    {
    }

    public bool HasUniformBlock(int index)
    {
        return false;
    }

    public ref ulong UniformBlockTag(int index)
    {
        throw new IndexOutOfRangeException();
    }
}
