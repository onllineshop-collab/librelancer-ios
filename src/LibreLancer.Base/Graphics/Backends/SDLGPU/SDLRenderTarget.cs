namespace LibreLancer.Graphics.Backends.SDLGPU;

abstract class SDLRenderTarget : IRenderTarget
{
    public abstract int Width { get; }
    public abstract int Height { get; }
    public abstract void UpdatePipelineKey(ref PipelineKey key);

    public abstract void GetTargetInfo(out SDL3.SDL_GPUColorTargetInfo colorInfo,
        out SDL3.SDL_GPUDepthStencilTargetInfo depthStencilInfo);

    public abstract bool HasStencil { get; }

    public abstract void Dispose();
}
