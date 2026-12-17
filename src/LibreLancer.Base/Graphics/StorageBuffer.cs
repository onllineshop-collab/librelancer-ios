// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using LibreLancer.Graphics.Backends;

namespace LibreLancer.Graphics;

public class StorageBuffer : IDisposable
{
    public int Stride { get; }
    public int Size { get; }
    public int SizeInBytes => Stride * Size;

    private IStorageBuffer impl;

    public StorageBuffer(RenderContext renderContext, int size, int stride)
    {
        if (stride % 16 != 0)
        {
            throw new Exception("StorageBuffer must be aligned to minimum 16");
        }
        impl = renderContext.Backend.CreateStorageBuffer(size, stride);
        Stride = stride;
        Size = size;
    }


    public int GetAlignedOffset(int input)
    {
        return impl.GetAlignedOffset(input);
    }


    public void BindTo(int binding, int offset, int length)
    {
        if (GetAlignedOffset(offset) != offset)
        {
            throw new InvalidOperationException("Uniform buffer alignment error");
        }
        if (length == 0)
            throw new InvalidOperationException();
        impl.BindTo(binding, offset, length);
    }

    public ref T Data<T>(int i) where T : unmanaged
    {
        if (i + Stride > SizeInBytes)
        {
            throw new IndexOutOfRangeException();
        }
        return ref impl.Data<T>(i);
    }

    public IntPtr BeginStreaming() => impl.BeginStreaming();

    //Count is for if emulation is required
    public void EndStreaming(int count) => impl.EndStreaming(count);

    public void Dispose() => impl.Dispose();
}
