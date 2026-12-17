using System;

namespace LibreLancer.Graphics.Backends;

internal interface IStorageBuffer : IDisposable
{
    int GetAlignedOffset(int input);
    void BindTo(int binding, int offset, int length);
    ref T Data<T>(int i) where T : unmanaged;
    IntPtr BeginStreaming();
    void EndStreaming(int length);
}
