using System;
using System.Drawing;

namespace LibreLancer.Graphics.Backends.SDLGPU;

class SDLRenderTarget2D : SDLRenderTarget, IRenderTarget2D
{
    public override int Width => ColorTarget.Width;
    public override int Height => ColorTarget.Height;

    public SDLTexture2D ColorTarget;
    public SDLDepthBuffer? DepthTarget;

    private SDLRenderContext ctx;

    public SDLRenderTarget2D(SDLRenderContext ctx, SDLTexture2D colorTarget, SDLDepthBuffer? depthTarget)
    {
        this.ctx = ctx;
        ColorTarget = colorTarget;
        DepthTarget = depthTarget;
    }

    public override void GetTargetInfo(out SDL3.SDL_GPUColorTargetInfo colorInfo, out SDL3.SDL_GPUDepthStencilTargetInfo depthStencilInfo)
    {
        if (DepthTarget != null)
        {
            depthStencilInfo = new() { texture = DepthTarget.Texture };
        }
        else
        {
            depthStencilInfo = default;
        }
        colorInfo = new()
        {
            texture = ColorTarget.Texture,
            mip_level = 0,
            layer_or_depth_plane = 0
        };
    }

    public override void Dispose()
    {

    }

    public override void UpdatePipelineKey(ref PipelineKey key)
    {
        if (DepthTarget == null)
        {
            key.DepthStencil = DepthStencilType.None;
        }
        else
        {
            key.DepthStencil = DepthTarget.HasStencil ? DepthStencilType.DepthStencil : DepthStencilType.Depth;
        }
        key.TargetFormat = ColorTarget.SDLFormat;
        key.MSAAMode = 0;
    }

    public override bool HasStencil => DepthTarget?.HasStencil ?? false;

    void BlitToBuffer(SDLRenderTarget2D other, Point offset)
    {
        ctx.Blit(new()
        {
            source = new()
            {
                texture = ColorTarget.Texture,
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

    public void BlitToScreen() => BlitToBuffer(ctx.WindowBackbuffer, Point.Zero);

    public void BlitToBuffer(RenderTarget2D other, Point offset) =>
        BlitToBuffer((SDLRenderTarget2D)other.Backing, offset);

    public void BlitToScreen(Point offset) => BlitToBuffer(ctx.WindowBackbuffer, offset);
}
