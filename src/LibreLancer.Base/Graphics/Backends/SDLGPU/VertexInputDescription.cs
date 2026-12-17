using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace LibreLancer.Graphics.Backends.SDLGPU;

unsafe class VertexInputDescription : IDisposable, IEquatable<VertexInputDescription>
{
    private static uint _idCounter = 1;

    public uint ID { get; private set; }
    public IntPtr Handle { get; }
    public int Size { get; }

    public ref SDL3.SDL_GPUVertexInputState VertexInputState =>
        ref Unsafe.AsRef<SDL3.SDL_GPUVertexInputState>((void*)Handle);

    public VertexInputDescription(
        ReadOnlySpan<SDL3.SDL_GPUVertexAttribute> attributes,
        ReadOnlySpan<SDL3.SDL_GPUVertexBufferDescription> descriptions)
    {
        var sz = sizeof(SDL3.SDL_GPUVertexInputState) +
                 sizeof(SDL3.SDL_GPUVertexAttribute) * attributes.Length +
                 sizeof(SDL3.SDL_GPUVertexBufferDescription) * descriptions.Length;
        Size = sz;
        IntPtr buffer = Marshal.AllocHGlobal(sz);
        Handle = buffer;
        buffer += sizeof(SDL3.SDL_GPUVertexInputState);
        VertexInputState.vertex_buffer_descriptions = (SDL3.SDL_GPUVertexBufferDescription*)buffer;
        VertexInputState.num_vertex_buffers = (uint)descriptions.Length;
        var descSpan = new Span<SDL3.SDL_GPUVertexBufferDescription>((void*)buffer, descriptions.Length);
        descriptions.CopyTo(descSpan);
        buffer += (int)VertexInputState.num_vertex_buffers * sizeof(SDL3.SDL_GPUVertexBufferDescription);
        VertexInputState.vertex_attributes = (SDL3.SDL_GPUVertexAttribute*)buffer;
        VertexInputState.num_vertex_attributes = (uint)attributes.Length;
        var attrSpan = new Span<SDL3.SDL_GPUVertexAttribute>((void*)buffer, attributes.Length);
        attributes.CopyTo(attrSpan);
    }

    public VertexInputDescription(
        int vertexStride,
        int? instanceStride,
        ReadOnlySpan<SDL3.SDL_GPUVertexAttribute> attributes)
    {
        var sz = sizeof(SDL3.SDL_GPUVertexInputState)
            + (instanceStride != null ? 2 : 1) * sizeof(SDL3.SDL_GPUVertexBufferDescription)
            + attributes.Length * sizeof(SDL3.SDL_GPUVertexAttribute);
        Size = sz;

        IntPtr buffer = Marshal.AllocHGlobal(sz);
        Handle = buffer;

        buffer += sizeof(SDL3.SDL_GPUVertexInputState);
        VertexInputState.vertex_buffer_descriptions = (SDL3.SDL_GPUVertexBufferDescription*)buffer;
        VertexInputState.num_vertex_buffers = 1;
        VertexInputState.vertex_buffer_descriptions[0] = new()
        {
            slot = 0,
            input_rate = SDL3.SDL_GPUVertexInputRate.SDL_GPU_VERTEXINPUTRATE_VERTEX,
            pitch = (uint)vertexStride,
        };
        if (instanceStride != null)
        {
            VertexInputState.vertex_buffer_descriptions[1] = new()
            {
                slot = 1,
                input_rate = SDL3.SDL_GPUVertexInputRate.SDL_GPU_VERTEXINPUTRATE_INSTANCE,
                pitch = (uint)instanceStride.Value
            };
            VertexInputState.num_vertex_buffers = 2;
        }
        buffer += (int)VertexInputState.num_vertex_buffers * sizeof(SDL3.SDL_GPUVertexBufferDescription);
        VertexInputState.vertex_attributes = (SDL3.SDL_GPUVertexAttribute*)buffer;
        VertexInputState.num_vertex_attributes = (uint)attributes.Length;
        var attrSpan = new Span<SDL3.SDL_GPUVertexAttribute>((void*)buffer, attributes.Length);
        attributes.CopyTo(attrSpan);
    }

    public void AssignID()
    {
        ID = Interlocked.Increment(ref _idCounter);
    }

    public void Dispose()
    {
        Marshal.FreeHGlobal(Handle);
    }

    public bool Equals(VertexInputDescription? other)
    {
        if (other is null)
            return false;
        var mySpan = new Span<byte>((void*)Handle, Size)
            .Slice(sizeof(SDL3.SDL_GPUVertexInputState));
        var otherSpan = new Span<byte>((void*)other.Handle, other.Size)
            .Slice(sizeof(SDL3.SDL_GPUVertexInputState));
        return VertexInputState.num_vertex_buffers ==
               other.VertexInputState.num_vertex_buffers &&
               VertexInputState.num_vertex_attributes ==
               other.VertexInputState.num_vertex_attributes &&
               mySpan.SequenceEqual(otherSpan);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not VertexInputDescription other)
        {
            return false;
        }
        return Equals(other);
    }

    public override int GetHashCode()
    {
        var mySpan = new Span<byte>((void*)Handle, Size)
            .Slice(sizeof(SDL3.SDL_GPUVertexInputState));
        return HashCode.Combine((int)VertexInputState.num_vertex_buffers,
            (int)VertexInputState.num_vertex_attributes, FNV1A.Hash(mySpan));
    }

    public static bool operator ==(VertexInputDescription? left, VertexInputDescription? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(VertexInputDescription? left, VertexInputDescription? right)
    {
        return !Equals(left, right);
    }
}
