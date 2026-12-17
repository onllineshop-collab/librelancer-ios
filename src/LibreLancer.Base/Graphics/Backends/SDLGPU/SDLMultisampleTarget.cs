namespace LibreLancer.Graphics.Backends.SDLGPU;

class SDLMultisampleTarget : SDLRenderTarget, IMultisampleTarget
{
    public override int Width => MSAATarget.Width;

    public override int Height => MSAATarget.Height;

    public SDLTexture2D MSAATarget;
    public SDLTexture2D ResolveTarget;
    public SDLDepthBuffer DepthTarget;
    public SDL3.SDL_GPUSampleCount SampleCount;

    private SDLRenderContext ctx;

    public SDLMultisampleTarget(SDLRenderContext ctx, int width, int height, SDL3.SDL_GPUSampleCount samples)
    {
        this.ctx = ctx;
        SampleCount = samples;
        MSAATarget = new(ctx, width, height, 1, SurfaceFormat.Bgra8,
            SDL3.SDL_GPUTextureUsageFlags.SDL_GPU_TEXTUREUSAGE_COLOR_TARGET, samples);
        ResolveTarget = new(ctx, width, height, 1, SurfaceFormat.Bgra8,
            SDL3.SDL_GPUTextureUsageFlags.SDL_GPU_TEXTUREUSAGE_COLOR_TARGET |
            SDL3.SDL_GPUTextureUsageFlags.SDL_GPU_TEXTUREUSAGE_SAMPLER);
        DepthTarget = new(ctx, width, height, false, samples);
    }

    public void BlitToScreen(Point offset) => BlitToBuffer(ctx.WindowBackbuffer, offset);

    public void BlitToRenderTarget(IRenderTarget2D rTarget) =>
        BlitToBuffer((SDLRenderTarget2D)rTarget, Point.Zero);

    void BlitToBuffer(SDLRenderTarget2D other, Point offset)
    {
        ctx.Blit(new()
        {
            source = new()
            {
                texture = ResolveTarget.Texture,
                mip_level = 0,
                layer_or_depth_plane = 0,
                x = 0,
                y = 0,
                w = (uint)Width,
                h = (uint)Height,
            },
            destination = new()
            {
                texture = other.ColorTarget.Texture,
                mip_level = 0,
                layer_or_depth_plane = 0,
                x = (uint)offset.X,
                y = (uint)offset.Y,
                w = (uint)Width,
                h = (uint)Height
            },
            load_op = SDL3.SDL_GPULoadOp.SDL_GPU_LOADOP_LOAD,
            flip_mode = SDL3.SDL_FlipMode.SDL_FLIP_NONE,
            filter = SDL3.SDL_GPUFilter.SDL_GPU_FILTER_LINEAR,
            cycle = false,
        });
    }

    public override void UpdatePipelineKey(ref PipelineKey key)
    {
        key.DepthStencil = DepthStencilType.Depth;
        key.TargetFormat = MSAATarget.SDLFormat;
        key.MSAAMode = (uint)SampleCount;
    }

    public override void GetTargetInfo(out SDL3.SDL_GPUColorTargetInfo colorInfo, out SDL3.SDL_GPUDepthStencilTargetInfo depthStencilInfo)
    {
        colorInfo = new()
        {
            texture = MSAATarget.Texture,
            mip_level = 0,
            layer_or_depth_plane = 0,
            resolve_texture = ResolveTarget.Texture,
            resolve_mip_level = 0,
            resolve_layer = 0
        };
        depthStencilInfo = new()
        {
            texture = DepthTarget.Texture
        };
    }

    public override bool HasStencil => false;

    public override void Dispose()
    {
        MSAATarget.Dispose();
        ResolveTarget.Dispose();
        DepthTarget.Dispose();
    }
}
