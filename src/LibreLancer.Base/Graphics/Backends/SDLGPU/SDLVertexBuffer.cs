using System;
using System.Runtime.InteropServices;
using LibreLancer.Graphics.Vertices;

namespace LibreLancer.Graphics.Backends.SDLGPU;

class SDLVertexBuffer : IVertexBuffer
{
    public IntPtr Buffer;
    public IVertexType VertexType { get; private set; }
    public int VertexCount { get; private set; }

    private SDLRenderContext ctx;

    public VertexBufferBinding Binding;
    public VertexInputDescription Input;
    public SDLElementBuffer? ElementBuffer;

    public VertexDeclaration Declaration;

    private IntPtr transferBuffer;
    private bool stream;

    public SDLVertexBuffer(SDLRenderContext ctx, IVertexType type, int length, bool isStream)
    {
        this.ctx = ctx;
        VertexType = type;
        VertexCount = length;
        Declaration = type.GetVertexDeclaration();
        var attributes = new SDL3.SDL_GPUVertexAttribute[Declaration.Elements.Length];
        for (int i = 0; i < Declaration.Elements.Length; i++)
        {
            var e = Declaration.Elements[i];
            attributes[i] = new()
            {
                buffer_slot = 0,
                format = (SDL3.SDL_GPUVertexElementFormat)(int)e.Type,
                location = (uint)e.Slot,
                offset = (uint)e.Offset
            };
        }
        Input = ctx.GetVertexInputDescription(Declaration.Stride, null, attributes);
        Buffer = CreateBuffer(ctx, Declaration.Stride * length);
        Binding = new(new() { buffer = Buffer, offset = 0 }, default, 1);
        if (isStream)
        {
            stream = true;
            transferBuffer = SDLChecked.SDL_CreateGPUTransferBuffer(ctx.Device, new()
            {
                props = 0,
                size = (uint)(Declaration.Stride * length),
                usage = SDL3.SDL_GPUTransferBufferUsage.SDL_GPU_TRANSFERBUFFERUSAGE_UPLOAD
            });
        }
    }

    static IntPtr CreateBuffer(
        SDLRenderContext ctx,
        int sizeInBytes)
    {
        var createInfo = new SDL3.SDL_GPUBufferCreateInfo();
        createInfo.usage = SDL3.SDL_GPUBufferUsageFlags.SDL_GPU_BUFFERUSAGE_VERTEX;
        createInfo.size = (uint)sizeInBytes;
        createInfo.props = 0;
        return SDLChecked.SDL_CreateGPUBuffer(ctx.Device, createInfo);
    }

    public void SetData<T>(ReadOnlySpan<T> data, SetOption discard, int offset) where T : unmanaged
    {
        var span = MemoryMarshal.Cast<T, byte>(data);
        var cycle = (offset == 0 && span.Length == (Declaration.Stride * VertexCount))
                    || discard == SetOption.Discard;
        ctx.SetBufferData(Buffer, offset * Declaration.Stride, span, cycle);
        if (cycle && ctx.PassData.VertexBinding == Binding)
            ctx.PassData.VertexBinding = default;
    }

    public void Expand(int newSize)
    {
        var newHandle = CreateBuffer(ctx, newSize * Declaration.Stride);
        SDL3.SDL_CopyGPUBufferToBuffer(
            ctx.CopyPass,
            new() { buffer = Buffer, offset = 0 },
            new() { buffer = newHandle, offset = 0 },
            (uint)(VertexCount * Declaration.Stride),
            false
        );
        SDL3.SDL_ReleaseGPUBuffer(ctx.Device, Buffer);
        if (stream)
        {
            SDL3.SDL_ReleaseGPUTransferBuffer(ctx.Device, transferBuffer);
            transferBuffer = SDLChecked.SDL_CreateGPUTransferBuffer(ctx.Device, new()
            {
                props = 0,
                size = (uint)(Declaration.Stride * newSize),
                usage = SDL3.SDL_GPUTransferBufferUsage.SDL_GPU_TRANSFERBUFFERUSAGE_UPLOAD
            });
        }
        Buffer = newHandle;
        VertexCount = newSize;
        Binding = new(new() { buffer = Buffer, offset = 0 }, default, 1);
    }

    public IntPtr BeginStreaming()
    {
        return SDL3.SDL_MapGPUTransferBuffer(ctx.Device, transferBuffer, true);
    }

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

    public void Draw(PrimitiveTypes primitiveType, int primitiveCount)
    {
        ctx.DrawGPUIndexedPrimitives(primitiveType, Binding, Input, ElementBuffer,
            0, 0, primitiveType.GetArrayLength(primitiveCount));
    }

    public void Draw(PrimitiveTypes primitiveType, int start, int primitiveCount)
    {
        ctx.DrawGPUIndexedPrimitives(primitiveType, Binding, Input, ElementBuffer,
            0, start, primitiveType.GetArrayLength(primitiveCount));
    }

    public void Draw(PrimitiveTypes primitiveType, int baseVertex, int startIndex, int primitiveCount)
    {
        ctx.DrawGPUIndexedPrimitives(primitiveType, Binding, Input, ElementBuffer,
            baseVertex, startIndex, primitiveType.GetArrayLength(primitiveCount));
    }

    public void DrawImmediateElements(PrimitiveTypes primitiveTypes, int baseVertex,
        ReadOnlySpan<ushort> elements)
    {
        if (elements.Length > ctx.ImmediateElements.IndexCount)
        {
            ctx.ImmediateElements.Expand(elements.Length);
        }
        ctx.ImmediateElements.SetDataCycled(elements);
        ctx.DrawGPUIndexedPrimitives(primitiveTypes, Binding, Input,
            ctx.ImmediateElements, baseVertex, 0, elements.Length);
    }

    public void SetElementBuffer(IElementBuffer elems)
    {
        ElementBuffer = (SDLElementBuffer)elems;
    }

    public void UnsetElementBuffer()
    {
        ElementBuffer = null;
    }

    public void Dispose()
    {
        SDL3.SDL_ReleaseGPUBuffer(ctx.Device, Buffer);
        if (stream)
        {
            SDL3.SDL_ReleaseGPUTransferBuffer(ctx.Device, transferBuffer);
        }
    }
}
