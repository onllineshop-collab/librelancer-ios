using System;

namespace LibreLancer.Graphics.Backends;

interface IInstanceBuffer : IDisposable
{
    IntPtr BeginStreaming();
    void EndStreaming(int count);
    void Draw(PrimitiveTypes primitiveType, int startIndex, int primitiveCount, int startInstance, int instanceCount);
}
