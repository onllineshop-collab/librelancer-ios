using System;

namespace LibreLancer.Graphics.Backends.SDLGPU;

static class SDLChecked
{
    public static IntPtr SDL_CreateGPUTransferBuffer(IntPtr device, in SDL3.SDL_GPUTransferBufferCreateInfo createinfo)
    {
        if (createinfo.size < 4)
            throw new InvalidOperationException("Buffer size cannot be <4");
        return SDL3.SDL_CreateGPUTransferBuffer(device, createinfo);
    }

    public static IntPtr SDL_CreateGPUBuffer(IntPtr device, in SDL3.SDL_GPUBufferCreateInfo createinfo)
    {
        if (createinfo.size < 4)
            throw new InvalidOperationException("Buffer size cannot be <4");
        return SDL3.SDL_CreateGPUBuffer(device, createinfo);

    }
}
