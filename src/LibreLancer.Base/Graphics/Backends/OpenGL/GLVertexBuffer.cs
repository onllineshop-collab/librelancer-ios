// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LibreLancer.Graphics.Vertices;

namespace LibreLancer.Graphics.Backends.OpenGL;

internal class GLVertexBuffer : IVertexBuffer
{
    private bool isDisposed = false;
    public int VertexCount { get; private set; }
    internal uint VBO;
    internal GLElementBuffer? ElementBuffer;
    internal VertexDeclaration Declaration;

    // GLES 3.0 has no glDrawElementsBaseVertex. The old fallback re-specified every vertex
    // attribute pointer whenever baseVertex changed, which costs a dozen GL calls per draw call
    // and made dense scenes (stations, cityscape starspheres, bars) CPU-bound on the A7.
    // Cache one VAO per baseVertex instead: switching baseVertex is then just a VAO bind.
    private readonly Dictionary<int, uint> vaos = new();
    private uint currentVao;
    private int activeBaseVertex = 0;
    private bool streaming;
    private readonly Type type;
    private readonly IVertexType vertextype;


    public IVertexType VertexType => vertextype;
    private GLRenderContext ctx;

    public GLVertexBuffer(GLRenderContext ctx, IVertexType type, int length, bool isStream = false)
    {
        this.ctx = ctx;
        this.type = type.GetType();
        vertextype = type;
        Create(length, isStream);
    }

    private uint CreateVao(int baseVertex)
    {
        GL.GenVertexArrays(1, out uint vao);
        GLBind.VertexArray(vao);
        GL.BindBuffer(GL.GL_ARRAY_BUFFER, VBO);
        IntPtr o = baseVertex * Declaration.Stride;
        foreach (var e in Declaration.Elements)
        {
            GL.EnableVertexAttribArray(e.Slot);
            var t = e.GetGLElement();
            if (t.Integer)
                GL.VertexAttribIPointer((uint)e.Slot, t.Elements, t.Type, Declaration.Stride, o + (IntPtr)(e.Offset));
            else
                GL.VertexAttribPointer((uint)e.Slot, t.Elements, t.Type, t.Normalized, Declaration.Stride, o + (IntPtr)(e.Offset));
        }
        if (ElementBuffer != null)
        {
            GL.BindBuffer(GL.GL_ELEMENT_ARRAY_BUFFER, ElementBuffer.Handle);
        }
        return vao;
    }

    private void InvalidateVaos()
    {
        GLBind.VertexArray(0);
        foreach (var v in vaos.Values)
        {
            GL.DeleteVertexArray(v);
        }
        vaos.Clear();
        currentVao = CreateVao(0);
        vaos[0] = currentVao;
        activeBaseVertex = 0;
    }

    private void Create(int length, bool isStream)
    {
        Declaration = vertextype.GetVertexDeclaration();
        VBO = GL.GenBuffer();
        var usageHint = isStream ? GL.GL_STREAM_DRAW : GL.GL_STATIC_DRAW;
        streaming = isStream;
        GLBind.VertexArray(0);
        GL.BindBuffer(GL.GL_ARRAY_BUFFER, VBO);
        GL.BufferData (GL.GL_ARRAY_BUFFER, (IntPtr)(length * Declaration.Stride), IntPtr.Zero, usageHint);
        if(isStream)
            buffer = UnsafeHelpers.Allocate(length * Declaration.Stride);
        currentVao = CreateVao(0);
        vaos[0] = currentVao;
        activeBaseVertex = 0;
        VertexCount = length;
    }

    public unsafe void SetData<T>(ReadOnlySpan<T> data, SetOption discard, int offset) where T : unmanaged
    {
        if (typeof(T) != type && typeof(T) != typeof(byte))
            throw new Exception("Data must be of type " + type.FullName);
        GLBind.VertexArray(currentVao);
        GL.BindBuffer(GL.GL_ARRAY_BUFFER, VBO);
        int sz = Unsafe.SizeOf<T>() * data.Length;
        fixed (T* ptr = &data.GetPinnableReference())
        {
            GL.BufferSubData (GL.GL_ARRAY_BUFFER, (IntPtr)(offset * Declaration!.Stride), (IntPtr)(sz), (IntPtr)ptr);
        }
    }

    public void Expand(int newSize)
    {
        if (newSize < VertexCount)
            throw new InvalidOperationException();
        var newHandle = GL.GenBuffer();
        GL.BindBuffer(GL.GL_COPY_READ_BUFFER, VBO);
        GL.BindBuffer(GL.GL_COPY_WRITE_BUFFER, newHandle);
        GL.BufferData(GL.GL_COPY_WRITE_BUFFER, new IntPtr(newSize * Declaration!.Stride), IntPtr.Zero, streaming ? GL.GL_STREAM_DRAW : GL.GL_STATIC_DRAW);
        GL.CopyBufferSubData(GL.GL_COPY_READ_BUFFER, GL.GL_COPY_WRITE_BUFFER, IntPtr.Zero, IntPtr.Zero, (IntPtr)(VertexCount * Declaration.Stride));
        GL.DeleteBuffer(VBO);
        VBO = newHandle;
        VertexCount = newSize;
        InvalidateVaos();
    }

    public void Draw(PrimitiveTypes primitiveType, int baseVertex, int startIndex, int primitiveCount)
    {
        long pt = FrameProfiler.BeginDetail();
        if (primitiveCount == 0) throw new InvalidOperationException("primitiveCount can't be 0");
        if (ElementBuffer == null)
            throw new InvalidOperationException("Cannot use drawElementsBaseVertex without element buffer");
        EnsureBaseVertex(baseVertex);
        FrameProfiler.MarkDetail(ProfSlot.VboBase, ref pt);
        ctx.Apply ();
        FrameProfiler.MarkDetail(ProfSlot.VboApply, ref pt);
        int indexElementCount = primitiveType.GetArrayLength (primitiveCount);
        GLBind.VertexArray (currentVao);
        if (GL.Extensions.BaseVertex)
        {
            GL.DrawElementsBaseVertex (primitiveType.GLType (),
                indexElementCount,
                GL.GL_UNSIGNED_SHORT,
                (IntPtr)(startIndex * 2),
                baseVertex);
        }
        else
        {
            GL.DrawElements(primitiveType.GLType(),
                indexElementCount,
                GL.GL_UNSIGNED_SHORT,
                (IntPtr)(startIndex * 2));
        }
        FrameProfiler.MarkDetail(ProfSlot.VboDrawCall, ref pt);
    }

    public unsafe void DrawImmediateElements(PrimitiveTypes primitiveTypes, int baseVertex, ReadOnlySpan<ushort> elements)
    {
        if (elements.Length == 0) throw new InvalidOperationException("elements length can't be 0");
        EnsureBaseVertex(baseVertex);
        ctx.Apply();
        GLBind.VertexArray(currentVao);
        var eb = GL.GenBuffer();
        GL.BindBuffer(GL.GL_ELEMENT_ARRAY_BUFFER, eb);
        fixed (ushort* ptr = &elements.GetPinnableReference())
            GL.BufferData(GL.GL_ELEMENT_ARRAY_BUFFER, (IntPtr)(elements.Length * 2), (IntPtr)ptr, GL.GL_STREAM_DRAW);
        if (GL.Extensions.BaseVertex)
        {
            GL.DrawElementsBaseVertex(primitiveTypes.GLType(),elements.Length, GL.GL_UNSIGNED_SHORT, IntPtr.Zero, baseVertex);
        }
        else
        {
            GL.DrawElements(primitiveTypes.GLType(),
                elements.Length,
                GL.GL_UNSIGNED_SHORT,
                0);
        }
        // Restore the element buffer binding stored in the currently bound VAO.
        GL.BindBuffer(GL.GL_ELEMENT_ARRAY_BUFFER, ElementBuffer?.Handle ?? 0);
        GL.DeleteBuffer(eb);
    }

    private const int STREAM_FLAGS = GL.GL_MAP_WRITE_BIT | GL.GL_MAP_INVALIDATE_BUFFER_BIT;
    private NativeBuffer? buffer;
    public IntPtr BeginStreaming()
    {
        if (isDisposed) throw new ObjectDisposedException(nameof(VertexBuffer));
        return (IntPtr)(buffer ?? throw new InvalidOperationException("Buffer was not initialized"));
    }

    //Count is for if emulation is required
    public void EndStreaming(int count)
    {
        if (count == 0)
        {
            return;
        }
        GL.BindBuffer(GL.GL_ARRAY_BUFFER, VBO);
        GL.BufferData(GL.GL_ARRAY_BUFFER, (IntPtr)(VertexCount * Declaration!.Stride), IntPtr.Zero, GL.GL_STREAM_DRAW);
        GL.BufferSubData(GL.GL_ARRAY_BUFFER, IntPtr.Zero, (IntPtr) (count * Declaration.Stride), (IntPtr)(buffer ?? throw new InvalidOperationException("Buffer was not initalized")));
    }

    public void Draw(PrimitiveTypes primitiveType, int primitiveCount)
    {
        if (isDisposed) throw new ObjectDisposedException(nameof(VertexBuffer));
        EnsureBaseVertex(0);
        ctx.Apply ();
        GLBind.VertexArray (currentVao);
        if (ElementBuffer != null) {
            int indexElementCount = primitiveType.GetArrayLength (primitiveCount);
            GL.DrawElements (primitiveType.GLType (),
                indexElementCount,
                GL.GL_UNSIGNED_SHORT,
                IntPtr.Zero
            );
        } else {
            int indexElementCount = primitiveType.GetArrayLength(primitiveCount);
            GL.DrawArrays (primitiveType.GLType (),
                0,
                indexElementCount
            );
        }
    }


    private void EnsureBaseVertex(int baseVertex)
    {
        if (GL.Extensions.BaseVertex)
            return;
        if (baseVertex == activeBaseVertex)
            return;
        if (!vaos.TryGetValue(baseVertex, out var vao))
        {
            vao = CreateVao(baseVertex);
            vaos[baseVertex] = vao;
        }
        activeBaseVertex = baseVertex;
        currentVao = vao;
    }

    public void Draw(PrimitiveTypes primitiveType,int start, int primitiveCount)
    {
        if (isDisposed) throw new ObjectDisposedException(nameof(VertexBuffer));
        EnsureBaseVertex(0);
        ctx.Apply();
        GLBind.VertexArray(currentVao);
        if (ElementBuffer != null)
        {
            int indexElementCount = primitiveType.GetArrayLength(primitiveCount);
            GL.DrawElements(primitiveType.GLType(),
                indexElementCount,
                GL.GL_UNSIGNED_SHORT,
                (IntPtr)(2 * start)
            );
        }
        else
        {
            int indexElementCount = primitiveType.GetArrayLength(primitiveCount);
            GL.DrawArrays(primitiveType.GLType(),
                start,
                indexElementCount
            );
        }
    }

    public void SetElementBuffer(IElementBuffer elems)
    {
        ElementBuffer = (GLElementBuffer)elems;
        InvalidateVaos();
        ElementBuffer.VertexBuffers.Add(this);
    }

    internal void RefreshElementBuffer()
    {
        if (ElementBuffer is null)
        {
            throw new InvalidOperationException("Elements buffer was not initialized");
        }
        InvalidateVaos();
    }

    public void UnsetElementBuffer()
    {
        ElementBuffer?.VertexBuffers.Remove(this);
        ElementBuffer = null;
        InvalidateVaos();
    }

    ~GLVertexBuffer()
    {
        if (!isDisposed)
        {
            FLLog.Error("GL", "VERTEX BUFFER LEAK");
        }
    }

    public void Dispose()
    {
        if (isDisposed) return;
        isDisposed = true;
        buffer?.Dispose();
        ElementBuffer?.VertexBuffers.Remove(this);
        GLBind.VertexArray(0);
        foreach (var v in vaos.Values)
        {
            GL.DeleteVertexArray(v);
        }
        vaos.Clear();
        GL.DeleteBuffer(VBO);
    }
}
