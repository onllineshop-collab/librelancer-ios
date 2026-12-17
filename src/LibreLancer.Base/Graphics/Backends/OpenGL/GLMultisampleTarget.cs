// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;

namespace LibreLancer.Graphics.Backends.OpenGL;

internal class GLMultisampleTarget : GLRenderTarget, IMultisampleTarget
{
    private uint texID;
    private uint fbo;
    private uint depthID;
    // OpenGL ES 3.0 has no multisampled textures (added in ES 3.1), so the colour attachment is a
    // multisampled renderbuffer on GLES and gets resolved through a blit instead.
    private bool colorIsRenderbuffer;
    public int Width { get; private set; }
    private int height;
    public override int Height => height;

    private GLRenderContext context;

    private uint resolveTexID;
    private uint resolveFboID;

    public override bool HasStencil => false;

    public GLMultisampleTarget(GLRenderContext context, int width, int height, int samples)
    {
        this.context = context;
        Width = width;
        this.height = height;

        depthID = GL.GenRenderbuffer();
        GL.BindRenderbuffer(GL.GL_RENDERBUFFER, depthID);
        GL.RenderbufferStorageMultisample(GL.GL_RENDERBUFFER, samples, GL.GL_DEPTH_COMPONENT24, width, height);
        GL.BindRenderbuffer(GL.GL_RENDERBUFFER, 0);

        fbo = GL.GenFramebuffer();
        GL.BindFramebuffer(GL.GL_FRAMEBUFFER, fbo);

        if (GL.GLES)
        {
            colorIsRenderbuffer = true;
            texID = GL.GenRenderbuffer();
            GL.BindRenderbuffer(GL.GL_RENDERBUFFER, texID);
            GL.RenderbufferStorageMultisample(GL.GL_RENDERBUFFER, samples, GL.GL_RGBA8, width, height);
            GL.BindRenderbuffer(GL.GL_RENDERBUFFER, 0);
            GL.FramebufferRenderbuffer(GL.GL_FRAMEBUFFER, GL.GL_COLOR_ATTACHMENT0, GL.GL_RENDERBUFFER, texID);
        }
        else
        {
            colorIsRenderbuffer = false;
            texID = GL.GenTexture();
            GLBind.BindTexture(0, GL.GL_TEXTURE_2D_MULTISAMPLE, texID);
            GL.TexImage2DMultisample(GL.GL_TEXTURE_2D_MULTISAMPLE, samples, GL.GL_RGBA, width, height, true);
            GL.FramebufferTexture2D(GL.GL_FRAMEBUFFER, GL.GL_COLOR_ATTACHMENT0, GL.GL_TEXTURE_2D_MULTISAMPLE, texID, 0);
        }

        GL.FramebufferRenderbuffer(GL.GL_FRAMEBUFFER,
            GL.GL_DEPTH_ATTACHMENT,
            GL.GL_RENDERBUFFER, depthID);
        int status = GL.CheckFramebufferStatus(GL.GL_FRAMEBUFFER);
        if (status != GL.GL_FRAMEBUFFER_COMPLETE)
        {
            FLLog.Error("GL", $"Multisample framebuffer incomplete (0x{status:X}), {width}x{height} {samples}x");
        }
        GL.BindFramebuffer(GL.GL_FRAMEBUFFER, GL.ScreenFramebuffer);
    }
    internal override void BindFramebuffer()
    {
        GL.BindFramebuffer(GL.GL_FRAMEBUFFER, fbo);
        if(!GL.GLES) GL.Enable(GL.GL_MULTISAMPLE);
    }

    private void CreateResolveFbo()
    {
        if (resolveFboID == 0)
        {
            resolveFboID = GL.GenFramebuffer();
            GL.BindFramebuffer(GL.GL_FRAMEBUFFER, resolveFboID);
            resolveTexID = GL.GenTexture();
            GLBind.Trash();
            GLBind.BindTextureForModify(0, GL.GL_TEXTURE_2D, resolveTexID);
            GL.TexImage2D(GL.GL_TEXTURE_2D, 0,
                GL.GL_RGBA,
                Width, Height, 0,
                GL.GL_RGBA, GL.GL_UNSIGNED_BYTE, IntPtr.Zero);
            GL.TexParameteri(GL.GL_TEXTURE_2D, GL.GL_TEXTURE_MIN_FILTER, GL.GL_NEAREST);
            GL.TexParameteri(GL.GL_TEXTURE_2D, GL.GL_TEXTURE_MAG_FILTER, GL.GL_NEAREST);
            GL.FramebufferTexture2D (GL.GL_FRAMEBUFFER,
                GL.GL_COLOR_ATTACHMENT0,
                GL.GL_TEXTURE_2D, resolveTexID, 0);
            GL.BindFramebuffer(GL.GL_FRAMEBUFFER, GL.ScreenFramebuffer);
        }
    }

    public void BlitToScreen(Point offset)
    {
        context.ApplyViewport();
        context.ApplyScissor();
        if(!GL.GLES) GL.Disable(GL.GL_MULTISAMPLE);
        int Y = context.ScreenHeight;
        int dstY0 = Y - (offset.Y + Height);
        int dstY1 = Y - offset.Y;
        // GLES does not allow an msaa buffer to be blitted with an offset
        if (offset != default && GL.GLES)
        {
            context.PrepareBlit(false);
            //create 2d rt
            CreateResolveFbo();
            //unbind everything
            GL.BindFramebuffer(GL.GL_FRAMEBUFFER, GL.ScreenFramebuffer);
            //read from our fbo
            GL.BindFramebuffer(GL.GL_READ_FRAMEBUFFER, fbo);
            //draw to the rt
            GL.BindFramebuffer(GL.GL_DRAW_FRAMEBUFFER, resolveFboID);
            GL.DrawBuffer(GL.GL_COLOR_ATTACHMENT0);
            //resolve msaa
            GL.BlitFramebuffer(0, 0, Width, Height, 0, 0, Width, Height, GL.GL_COLOR_BUFFER_BIT, GL.GL_NEAREST);
            //blit resolved to screen
            GL.BindFramebuffer(GL.GL_READ_FRAMEBUFFER, resolveFboID);
            GL.BindFramebuffer(GL.GL_DRAW_FRAMEBUFFER, GL.ScreenFramebuffer);
            GL.DrawScreenBuffer();
            GL.BlitFramebuffer(0, Height, Width, 0, offset.X, dstY0, offset.X + Width, dstY1, GL.GL_COLOR_BUFFER_BIT, GL.GL_NEAREST);
            GL.BindFramebuffer(GL.GL_READ_FRAMEBUFFER, GL.ScreenFramebuffer);
            GL.BindFramebuffer(GL.GL_DRAW_FRAMEBUFFER, GL.ScreenFramebuffer);
            GL.DrawScreenBuffer();
            return;
        }
        context.PrepareBlit(false);
        //Unbind everything
        GL.BindFramebuffer(GL.GL_FRAMEBUFFER, GL.ScreenFramebuffer);
        //read from our fbo
        GL.BindFramebuffer(GL.GL_READ_FRAMEBUFFER, fbo);
        //draw to the back buffer
        GL.BindFramebuffer(GL.GL_DRAW_FRAMEBUFFER, GL.ScreenFramebuffer);
        GL.DrawScreenBuffer();
        //blit
        GL.BlitFramebuffer(0, Height, Width, 0, offset.X, dstY0, offset.X + Width, dstY1, GL.GL_COLOR_BUFFER_BIT, GL.GL_NEAREST);
        GL.BindFramebuffer(GL.GL_READ_FRAMEBUFFER, GL.ScreenFramebuffer);
        GL.BindFramebuffer(GL.GL_DRAW_FRAMEBUFFER, GL.ScreenFramebuffer);
        GL.DrawScreenBuffer();
    }

    public void BlitToRenderTarget(IRenderTarget2D rTarget)
    {
        if (!GL.GLES) GL.Disable(GL.GL_MULTISAMPLE);
        context.PrepareBlit(false);
        //Unbind everything
        GL.BindFramebuffer(GL.GL_FRAMEBUFFER, GL.ScreenFramebuffer);
        //read from our fbo
        GL.BindFramebuffer(GL.GL_READ_FRAMEBUFFER, fbo);
        //draw to the fbo
        GL.BindFramebuffer(GL.GL_DRAW_FRAMEBUFFER, ((GLRenderTarget2D)rTarget).FBO);
        GL.DrawBuffer(GL.GL_COLOR_ATTACHMENT0);
        //blit
        GL.BlitFramebuffer(0, 0, Width, Height, 0, 0, Width, Height, GL.GL_COLOR_BUFFER_BIT, GL.GL_NEAREST);
        //reset state
        GL.BindFramebuffer(GL.GL_DRAW_FRAMEBUFFER, GL.ScreenFramebuffer);
        GL.BindFramebuffer(GL.GL_READ_FRAMEBUFFER, GL.ScreenFramebuffer);
        GL.DrawScreenBuffer();
    }

    public override void Dispose()
    {
        GL.DeleteFramebuffer(fbo);
        GL.DeleteRenderbuffer(depthID);
        if (colorIsRenderbuffer)
            GL.DeleteRenderbuffer(texID);
        else
            GL.DeleteTexture(texID);
        if (resolveTexID != 0)
        {
            GL.DeleteFramebuffer(resolveFboID);
            GL.DeleteTexture(resolveTexID);
        }
    }
}
