using System;
using LibreLancer.Graphics.Vertices;

namespace LibreLancer.Graphics.Backends.OpenGL;

class GLInstanceBuffer : IInstanceBuffer
{
    private uint VAO;
    private uint VBO;
    private VertexDeclaration instanceDecl;
    private NativeBuffer buffer;
    private GLRenderContext ctx;
    private GLVertexBuffer parent;
    private uint boundElements = 0;
    private bool isDisposed = false;
    private int activeBaseInstance = 0;

    public int Length { get; private set; }

    public GLInstanceBuffer(GLRenderContext context, GLVertexBuffer parent, IVertexType type,
        int size)
    {
        GL.GenVertexArrays (1, out VAO);
        GLBind.VertexArray(VAO);
        SetPointers(parent.VBO, parent.Declaration, false, 0);
        instanceDecl = type.GetVertexDeclaration();
        VBO = GL.GenBuffer();
        GL.BindBuffer(GL.GL_ARRAY_BUFFER, VBO);
        GL.BufferData (GL.GL_ARRAY_BUFFER, (IntPtr)(size * instanceDecl.Stride), IntPtr.Zero, GL.GL_STREAM_DRAW);
        SetPointers(VBO, instanceDecl, true, 0);
        ctx = context;
        this.parent = parent;
        buffer = UnsafeHelpers.Allocate(size * instanceDecl.Stride);
        Length = size;
    }

    public void Draw(PrimitiveTypes primitiveType, int startIndex, int primitiveCount, int startInstance, int instanceCount)
    {
        if (primitiveCount == 0) throw new InvalidOperationException("primitiveCount can't be 0");
        ctx.Apply ();
        GLBind.VertexArray (VAO);
        uint reqElements = parent.ElementBuffer?.Handle ?? 0;
        if (reqElements != boundElements)
        {
            GL.BindBuffer(GL.GL_ELEMENT_ARRAY_BUFFER, reqElements);
            boundElements = reqElements;
        }
        EnsureBaseInstance(startInstance);
        if (boundElements != 0)
        {
            int indexElementCount = primitiveType.GetArrayLength (primitiveCount);
            if (GL.Extensions.BaseInstance)
            {
                GL.DrawElementsInstancedBaseInstance (primitiveType.GLType (),
                    indexElementCount,
                    GL.GL_UNSIGNED_SHORT,
                    (IntPtr)startIndex,
                    (IntPtr)instanceCount,
                    (uint)startInstance
                );
            }
            else
            {
                GL.DrawElementsInstanced (primitiveType.GLType (),
                    indexElementCount,
                    GL.GL_UNSIGNED_SHORT,
                    (IntPtr)startIndex,
                    (IntPtr)instanceCount
                );
            }
        }
        else
        {
            int indexElementCount = primitiveType.GetArrayLength(primitiveCount);
            if (GL.Extensions.BaseInstance)
            {
                GL.DrawArraysInstancedBaseInstance(primitiveType.GLType (),
                    startIndex,
                    indexElementCount,
                    (IntPtr)instanceCount,
                    (uint)startInstance);
            }
            else
            {
                GL.DrawArraysInstanced (primitiveType.GLType (),
                    startIndex,
                    indexElementCount,
                    (IntPtr)instanceCount
                );
            }
        }
    }

    public IntPtr BeginStreaming()
    {
        if (isDisposed) throw new ObjectDisposedException(nameof(VertexBuffer));
        return buffer.Handle;
    }

    //Count is for if emulation is required
    public void EndStreaming(int count)
    {
        if (count == 0)
        {
            return;
        }

        GL.BindBuffer(GL.GL_ARRAY_BUFFER, VBO);
        GL.BufferData(GL.GL_ARRAY_BUFFER, (IntPtr)(Length * instanceDecl.Stride), IntPtr.Zero, GL.GL_STREAM_DRAW);
        GL.BufferSubData(GL.GL_ARRAY_BUFFER, IntPtr.Zero, (IntPtr) (count * instanceDecl.Stride), (IntPtr)(buffer ?? throw new InvalidOperationException("Buffer was not initalized")));
    }


    private void EnsureBaseInstance(int baseInstance)
    {
        if (GL.Extensions.BaseInstance)
            return;
        if (baseInstance != activeBaseInstance)
        {
            SetPointers(VBO, instanceDecl, true, baseInstance);
            activeBaseInstance = baseInstance;
        }
    }

    private void SetPointers(uint vbo, VertexDeclaration decl, bool instanced, int baseVertex)
    {
        GLBind.VertexArray(VAO);
        GL.BindBuffer(GL.GL_ARRAY_BUFFER, vbo);
        IntPtr o = baseVertex * decl.Stride;
        foreach (var e in decl.Elements) {
            GL.EnableVertexAttribArray (e.Slot);
            var t = e.GetGLElement();
            if(t.Integer)
                GL.VertexAttribIPointer ((uint)e.Slot, t.Elements, t.Type, decl.Stride, o + (IntPtr)(e.Offset));
            else
                GL.VertexAttribPointer ((uint)e.Slot, t.Elements, t.Type, t.Normalized, decl.Stride, o + (IntPtr)(e.Offset));
            if (instanced)
                GL.VertexAttribDivisor((uint)e.Slot, 1);
        }
    }

    public void Dispose()
    {
        if (isDisposed) return;
        isDisposed = true;
        buffer.Dispose();
        GL.DeleteBuffer(VBO);
        GL.DeleteVertexArray (VAO);
        GLBind.VertexArray(0);
    }
}
