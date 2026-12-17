using System;
using System.Numerics;

namespace LibreLancer.Graphics.Backends;

internal interface IShader
{
    void SetUniformBlock<T>(int index, ref T data, bool forceUpdate) where T : unmanaged;
    bool HasUniformBlock(int index);
    ref ulong UniformBlockTag(int index);
}
