using System;
using System.Runtime.InteropServices;

namespace LibreLancer.Graphics.Backends.SDLGPU;

class SDLElementBuffer : IElementBuffer
{
    public IntPtr Buffer;

    private SDLRenderContext ctx;

    public int IndexCount { get; private set; }

    public SDLElementBuffer(SDLRenderContext context, int count)
    {
        Buffer = CreateBuffer(context, count * 2);
        IndexCount = count;
        ctx = context;
    }

    static IntPtr CreateBuffer(
        SDLRenderContext ctx,
        int sizeInBytes)
    {
        var createInfo = new SDL3.SDL_GPUBufferCreateInfo();
        createInfo.usage = SDL3.SDL_GPUBufferUsageFlags.SDL_GPU_BUFFERUSAGE_INDEX;
        createInfo.size = (uint)sizeInBytes;
        createInfo.props = 0;
        return SDLChecked.SDL_CreateGPUBuffer(ctx.Device, createInfo);
    }

    public void SetData(ReadOnlySpan<ushort> data, SetOption discard, int start)
    {
        if ((start == 0 && IndexCount == data.Length) ||
            discard == SetOption.Discard)
        {
            SetDataCycled(data);
        }
        else
        {
            var span = MemoryMarshal.Cast<ushort, byte>(data);
            ctx.SetBufferData(Buffer, (start * 2), span, false);
        }
    }

    public void SetDataCycled(ReadOnlySpan<ushort> data)
    {
        var span = MemoryMarshal.Cast<ushort, byte>(data);
        ctx.SetBufferData(Buffer, 0, span, true);
        if (ctx.PassData.ElementBuffer == Buffer) //unbind on cycle
            ctx.PassData.ElementBuffer = IntPtr.Zero;
    }

    public void Expand(int newSize)
    {
        var newHandle = CreateBuffer(ctx, newSize * 2);
        SDL3.SDL_CopyGPUBufferToBuffer(
            ctx.CopyPass,
            new() { buffer = Buffer, offset = 0 },
            new() { buffer = newHandle, offset = 0 },
            (uint)(IndexCount * 2),
            false
        );
        SDL3.SDL_ReleaseGPUBuffer(ctx.Device, Buffer);
        Buffer = newHandle;
        IndexCount = newSize;
    }

    public void Dispose()
    {
        SDL3.SDL_ReleaseGPUBuffer(ctx.Device, Buffer);
    }
}
