// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;

namespace LibreLancer.Graphics.Backends.OpenGL;

internal sealed class GLUniformStorageBuffer : GLAbstractStorage, IStorageBuffer
{
    private int stride;
    private int size;
    private int alignment;
    private IntPtr mapping;
    private GLRenderContext ctx;

    public uint ID;

    public GLUniformStorageBuffer(int size, int stride, GLRenderContext ctx) : base(ctx)
    {
        this.stride = stride;
        this.size = size;
        this.ctx = ctx;

        ID = GL.GenBuffer();
        GLBind.UniformBuffer(ID);
        GL.BufferData(GL.GL_UNIFORM_BUFFER, new IntPtr(size * stride), IntPtr.Zero, GL.GL_DYNAMIC_DRAW);

        GL.GetIntegerv(GL.GL_UNIFORM_BUFFER_OFFSET_ALIGNMENT, out alignment);
    }

    public int GetAlignedOffset(int input)
    {
        if (alignment <= 16)
        {
            return input;
        }

        int offset = input;
        return (offset + alignment - 1) / alignment * alignment;
    }

    public override void BindCurrent(int index, IntPtr start, IntPtr length)
    {
        GL.BindBufferRange(GL.GL_UNIFORM_BUFFER, (uint) index,ID, start, length);
    }

    public void BindTo(int binding, int offset, int length)
    {
        var startPtr = (IntPtr)offset;
        if (startPtr + (long)length > size * stride)
            throw new IndexOutOfRangeException();
        ctx.RequestedStores[binding - 8] = new(this, offset, length);
    }

    public unsafe ref T Data<T>(int i) where T : unmanaged
    {
        if (i >= (size * stride))
        {
            throw new IndexOutOfRangeException();
        }

        if (mapping == IntPtr.Zero)
        {
            throw new InvalidOperationException();
        }

        return ref ((T*)(mapping + i))[0];
    }


    // GL_MAP_INVALIDATE_BUFFER_BIT causes slowdowns on intel hardware, but on GLES (PowerVR on
    // iOS) mapping without it makes the driver wait for the GPU to finish using the previous
    // frame's buffer before returning a pointer (which serialised CPU and GPU every frame).
    public IntPtr BeginStreaming()
    {
        if (mapping != IntPtr.Zero) throw new InvalidOperationException("Already mapped!");
        GLBind.UniformBuffer(ID);
        uint flags = (uint)GL.GL_MAP_WRITE_BIT;
        if (GL.GLES)
            flags |= (uint)GL.GL_MAP_INVALIDATE_BUFFER_BIT;
        mapping = GL.MapBufferRange(GL.GL_UNIFORM_BUFFER, 0, size * stride, flags);
        return mapping;
    }

    public void EndStreaming(int length)
    {
        if (mapping == IntPtr.Zero) throw new InvalidOperationException("Not mapped!");
        mapping = IntPtr.Zero;
        GLBind.UniformBuffer(ID);
        GL.UnmapBuffer(GL.GL_UNIFORM_BUFFER);
        for (int i = 0; i < ctx.BoundStores.Length; i++)
        {
            if (ctx.BoundStores[i].Binding == this)
                ctx.BoundStores[i] = default;
        }
    }

    public override void Dispose()
    {
        base.Dispose();
        GL.DeleteBuffer(ID);
    }
}
