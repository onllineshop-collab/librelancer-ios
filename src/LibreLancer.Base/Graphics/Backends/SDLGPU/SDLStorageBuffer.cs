using System;

namespace LibreLancer.Graphics.Backends.SDLGPU;

class SDLStorageBuffer : IStorageBuffer
{
    public IntPtr Buffer;

    public bool IsDisposed { get; private set; }

    private IntPtr transferBuffer;
    private IntPtr mapping;
    private SDLRenderContext ctx;

    private int stride;

    public int GetAlignedOffset(int input) => (input + stride - 1) / stride * stride;



    public SDLStorageBuffer(int size, int stride, SDLRenderContext ctx)
    {
        this.stride = stride;
        this.ctx = ctx;
        uint sizeInBytes = (uint)(size * stride);
        Buffer = SDLChecked.SDL_CreateGPUBuffer(ctx.Device, new()
        {
            usage = SDL3.SDL_GPUBufferUsageFlags.SDL_GPU_BUFFERUSAGE_GRAPHICS_STORAGE_READ,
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


    public void BindTo(int binding, int start, int count)
    {
        ctx.StorageBindings[binding] = new(this, start / stride);
    }

    public unsafe ref T Data<T>(int i) where T : unmanaged
    {
        if (mapping == IntPtr.Zero)
        {
            throw new InvalidOperationException();
        }
        return ref ((T*)(mapping + i))[0];
    }

    public IntPtr BeginStreaming()
    {
        mapping = SDL3.SDL_MapGPUTransferBuffer(ctx.Device, transferBuffer, true);
        return mapping;
    }

    public void EndStreaming(int length)
    {
        SDL3.SDL_UnmapGPUTransferBuffer(ctx.Device, transferBuffer);
        mapping = IntPtr.Zero;
        if (length > 0)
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
                    size = (uint)length
                },
                true);
        }
    }

    public void Dispose()
    {
        if (IsDisposed)
            return;
        IsDisposed = true;
        SDL3.SDL_ReleaseGPUBuffer(ctx.Device, Buffer);
        SDL3.SDL_ReleaseGPUTransferBuffer(ctx.Device, transferBuffer);
    }
}
