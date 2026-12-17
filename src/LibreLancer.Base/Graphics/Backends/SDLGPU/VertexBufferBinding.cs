using System;
using System.Runtime.InteropServices;

namespace LibreLancer.Graphics.Backends.SDLGPU;

[StructLayout(LayoutKind.Sequential)]
struct VertexBufferBinding(SDL3.SDL_GPUBufferBinding vertex, SDL3.SDL_GPUBufferBinding instance, int count)
{
    public SDL3.SDL_GPUBufferBinding Vertex = vertex;
    public SDL3.SDL_GPUBufferBinding Instance = instance;
    public int Count = count;

    static bool BindingEquals(SDL3.SDL_GPUBufferBinding a, SDL3.SDL_GPUBufferBinding b) =>
        a.buffer == b.buffer && a.offset == b.offset;
    public bool Equals(VertexBufferBinding other)
    {
        return BindingEquals(Vertex, other.Vertex) &&
               BindingEquals(Instance, other.Instance) && Count == other.Count;
    }

    public override bool Equals(object? obj)
    {
        return obj is VertexBufferBinding other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Vertex.buffer, Vertex.offset, Instance.buffer, Instance.offset, Count);
    }

    public static bool operator ==(VertexBufferBinding left, VertexBufferBinding right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(VertexBufferBinding left, VertexBufferBinding right)
    {
        return !left.Equals(right);
    }


}
