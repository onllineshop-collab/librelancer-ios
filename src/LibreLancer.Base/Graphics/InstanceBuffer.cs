using System;
using LibreLancer.Graphics.Backends;
using LibreLancer.Graphics.Vertices;

namespace LibreLancer.Graphics;

public class InstanceBuffer : IDisposable
{
    private IInstanceBuffer backing;

    public VertexBuffer Parent { get; private set; }

    public InstanceBuffer(RenderContext renderContext, VertexBuffer parent, IVertexType type, int length)
    {
        backing = renderContext.Backend.CreateInstanceBuffer(parent.Backing, type, length);
        Parent = parent;
    }

    public void Draw(PrimitiveTypes primitiveType, int startIndex, int primitiveCount, int startInstance, int instanceCount)
    {
        VertexBuffer.TotalDrawcalls++;
        FrameProfiler.AddDrawCall();
        backing.Draw(primitiveType, startIndex, primitiveCount, startInstance, instanceCount);
    }

    public IntPtr BeginStreaming()
    {
        return backing.BeginStreaming();
    }

    public void EndStreaming(int count)
    {
        backing.EndStreaming(count);
    }

    public void Dispose()
    {
        backing.Dispose();
    }
}
