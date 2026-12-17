using System;
using LibreLancer.Graphics.Vertices;

namespace LibreLancer.Graphics.Backends.SDLGPU;

class SDLInstanceBuffer : IInstanceBuffer
{
    public SDLVertexBuffer Parent;
    public IntPtr Buffer;

    public VertexBufferBinding Binding =>
        new(Parent.Binding.Vertex, new() { buffer = Buffer, offset = 0 }, 2);

    public VertexInputDescription Input;
    public VertexDeclaration Declaration;

    private SDLRenderContext ctx;
    private IntPtr transferBuffer;


    public SDLInstanceBuffer(SDLRenderContext context, SDLVertexBuffer parent, IVertexType type,
        int size)
    {
        Declaration = type.GetVertexDeclaration();
        Parent = parent;
        ctx = context;
        var attributes = new SDL3.SDL_GPUVertexAttribute[Parent.Declaration.Elements.Length +
                                                         Declaration.Elements.Length];
        var parentAttributes = attributes.AsSpan(0, Parent.Declaration.Elements.Length);
        var selfAttributes = attributes.AsSpan(Parent.Declaration.Elements.Length);
        for (int i = 0; i < Parent.Declaration.Elements.Length; i++)
        {
            var e = Parent.Declaration.Elements[i];
            parentAttributes[i] = new()
            {
                buffer_slot = 0,
                format = (SDL3.SDL_GPUVertexElementFormat)(int)e.Type,
                location = (uint)e.Slot,
                offset = (uint)e.Offset
            };
        }
        for (int i = 0; i < Declaration.Elements.Length; i++)
        {
            var e = Declaration.Elements[i];
            selfAttributes[i] = new()
            {
                buffer_slot = 1,
                format = (SDL3.SDL_GPUVertexElementFormat)(int)e.Type,
                location = (uint)e.Slot,
                offset = (uint)e.Offset
            };
        }
        Input = ctx.GetVertexInputDescription(Parent.Declaration.Stride, Declaration.Stride, attributes);
        uint sizeInBytes = (uint)(Declaration.Stride * size);
        Buffer = SDLChecked.SDL_CreateGPUBuffer(ctx.Device, new()
        {
            usage = SDL3.SDL_GPUBufferUsageFlags.SDL_GPU_BUFFERUSAGE_VERTEX,
            size = sizeInBytes,
            props = 0
        });
        transferBuffer = SDLChecked.SDL_CreateGPUTransferBuffer(ctx.Device, new()
        {
            usage = SDL3.SDL_GPUTransferBufferUsage.SDL_GPU_TRANSFERBUFFERUSAGE_UPLOAD,
            size = sizeInBytes,
            props = 0
        });
    }



    public IntPtr BeginStreaming() => SDL3.SDL_MapGPUTransferBuffer(ctx.Device, transferBuffer, true);

    public void EndStreaming(int count)
    {
        SDL3.SDL_UnmapGPUTransferBuffer(ctx.Device, transferBuffer);
        if (count > 0)
        {
            SDL3.SDL_UploadToGPUBuffer(
                ctx.CopyPass,
                new() {
                    transfer_buffer = transferBuffer,
                    offset = 0
                },
                new() {
                    buffer = Buffer,
                    offset = 0,
                    size = (uint)(count * Declaration.Stride)
                },
                true);
            if (ctx.PassData.VertexBinding == Binding)
                ctx.PassData.VertexBinding = default;
        }
    }

    public void Draw(PrimitiveTypes primitiveType, int startIndex, int primitiveCount, int startInstance, int instanceCount)
    {
        ctx.DrawGPUIndexedPrimitives(primitiveType, Binding, Input, Parent.ElementBuffer, 0, startIndex,
            primitiveType.GetArrayLength(primitiveCount), instanceCount, startInstance);
    }

    public void Dispose()
    {
        SDL3.SDL_ReleaseGPUBuffer(ctx.Device, Buffer);
        SDL3.SDL_ReleaseGPUTransferBuffer(ctx.Device, transferBuffer);
    }
}
