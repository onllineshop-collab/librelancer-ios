// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package.

using System;

namespace LibreLancer.Graphics.Backends.OpenGL;

internal sealed class GLUniformStorageBuffer : GLAbstractStorage, IStorageBuffer
{
    // Mapping a UBO that pending draw calls still reference makes PowerVR's GLES driver wait for
    // the GPU (serialising CPU submission with rendering).  Instead of mapping the same backing
    // store every frame, rotate through several GL buffers.
    private const int RING_SIZE = 4;

    private int stride;
    private int size;
    private int alignment;
    private IntPtr mapping;
    private GLRenderContext ctx;
    private readonly uint[] ids = new uint[RING_SIZE];
    private int current = RING_SIZE - 1;

    public uint ID => ids[current];

    public GLUniformStorageBuffer(int size, int stride, GLRenderContext ctx) : base(ctx)
    {
        this.stride = stride;
        this.size = size;
        this.ctx = ctx;

        for (int i = 0; i < RING_SIZE; i++)
        {
            ids[i] = GL.GenBuffer();
            GLBind.UniformBuffer(ids[i]);
            GL.BufferData(GL.GL_UNIFORM_BUFFER, new IntPtr(size * stride), IntPtr.Zero, GL.GL_DYNAMIC_DRAW);
        }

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
        GL.BindBufferRange(GL.GL_UNIFORM_BUFFER, (uint) index, ID, start, length);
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


    public IntPtr BeginStreaming()
    {
        if (mapping != IntPtr.Zero) throw new InvalidOperationException("Already mapped!");
        current = (current + 1) % RING_SIZE;
        GLBind.UniformBuffer(ID);
        mapping = GL.MapBufferRange(GL.GL_UNIFORM_BUFFER, 0, size * stride,
            GL.GL_MAP_WRITE_BIT);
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
        for (int i = 0; i < RING_SIZE; i++)
            GL.DeleteBuffer(ids[i]);
    }
}
