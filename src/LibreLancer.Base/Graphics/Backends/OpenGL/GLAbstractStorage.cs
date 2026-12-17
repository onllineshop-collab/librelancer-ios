using System;

namespace LibreLancer.Graphics.Backends.OpenGL;

abstract class GLAbstractStorage(GLRenderContext ctx) : IDisposable
{
    public abstract void BindCurrent(int index, IntPtr start, IntPtr length);

    public virtual void Dispose()
    {
        for (int i = 0; i < ctx.RequestedStores.Length; i++)
        {
            if (ctx.RequestedStores[i].Binding == this)
            {
                ctx.RequestedStores[i] = default;
            }
            if (ctx.BoundStores[i].Binding == this)
            {
                ctx.BoundStores[i] = default;
            }
        }
    }
}
