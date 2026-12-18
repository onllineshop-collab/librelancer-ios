// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;

namespace LibreLancer.Graphics.Backends.OpenGL;

internal abstract class GLTexture : ITexture
{
    public uint ID;
    public SurfaceFormat Format { get; protected set; }

    public int LevelCount
    {
        get;
        protected set;
    }

    public bool IsDisposed { get; private set; }

    /// <summary>Whether the GL implementation can sample this compressed format directly.</summary>
    protected static bool SupportsCompressed(SurfaceFormat format) => format switch
    {
        SurfaceFormat.Dxt1 or SurfaceFormat.Dxt3 or SurfaceFormat.Dxt5 => GL.Extensions.S3TC,
        SurfaceFormat.Rgtc1 or SurfaceFormat.Rgtc2 => GL.Extensions.RGTC,
        SurfaceFormat.Etc2Rgb or SurfaceFormat.Etc2Rgba => GL.Extensions.ETC2,
        _ => false
    };

    public abstract void SetSamplerState(int unit, SamplerState samplerState);

    public abstract void BindTo(int unit);
    protected abstract void BindForModify(int unit);

    protected GLRenderContext rc;

    protected GLTexture(GLRenderContext ctx)
    {
        rc = ctx;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            return (int)ID;
        }
    }

    protected unsafe ReadOnlySpan<byte> ConvertData (ReadOnlySpan<byte> input, int w, int h)
    {
        if (Format == SurfaceFormat.Bgra8 && GL.GLES && !GL.Extensions.BGRA)
        {
            // GLES without GL_EXT_texture_format_BGRA8888: upload as RGBA
            var swizzled = new byte[input.Length];
            fixed (byte* iptr = input)
            fixed (byte* optr = swizzled)
            {
                var n = Math.Min(w * h, input.Length / 4);
                for (var i = 0; i < n; i++)
                {
                    optr[i * 4 + 0] = iptr[i * 4 + 2];
                    optr[i * 4 + 1] = iptr[i * 4 + 1];
                    optr[i * 4 + 2] = iptr[i * 4 + 0];
                    optr[i * 4 + 3] = iptr[i * 4 + 3];
                }
            }
            return swizzled;
        }

        if (Format != SurfaceFormat.Bgra5551)
        {
            return input;
        }

        var output = new byte[input.Length];
        fixed (byte* iptr = input)
        fixed(byte *optr = output)
        {
            var us = (ushort*) iptr;
            var os = (ushort*) optr;
            var n = Math.Min(w * h, input.Length / 2);
            for(var i = 0; i < n; i++)
            {
                var p = us[i];
                var a = (p >> 15) & 0x01;
                var r = (p >> 10) & 0x1F;
                var g = (p >> 5) & 0x1F;
                var b = (p >> 0) & 0x1F;
                os[i] = (ushort)(r << 11 | g << 6 | b << 1 | a);
            }
        }

        return output;
    }

    protected static void GetMipSize(int level, int inWidth, int inHeight, out int width, out int height)
    {
        width = inWidth;
        height = inHeight;
        int i = 0;
        while (i < level) {
            width /= 2;
            if (width < 1) width = 1;
            height /= 2;
            if (height < 1) height = 1;
            i++;
        }
    }

    private TextureFiltering appliedFiltering = (TextureFiltering) (-1);
    private int appliedAnisotropy = -1;

    protected void SetTargetFiltering(int unit, int target, TextureFiltering filtering)
    {
        if (appliedFiltering == filtering &&
            appliedAnisotropy == rc.AnisotropyLevel)
            return;
        BindForModify(unit);
        appliedFiltering = filtering;
        appliedAnisotropy = rc.AnisotropyLevel;
        if (LevelCount > 1)
        {
            if (GL.Extensions.Anisotropy && filtering != TextureFiltering.Anisotropic) {
                GL.TexParameterf(target, GL.GL_TEXTURE_MAX_ANISOTROPY_EXT, 1);
            }
            switch (filtering)
            {
                case TextureFiltering.Anisotropic:
                    GL.TexParameteri(target, GL.GL_TEXTURE_MIN_FILTER, GL.GL_LINEAR_MIPMAP_LINEAR);
                    GL.TexParameteri(target, GL.GL_TEXTURE_MAG_FILTER, GL.GL_LINEAR);
                    if(GL.Extensions.Anisotropy) {
                        GL.TexParameterf(target, GL.GL_TEXTURE_MAX_ANISOTROPY_EXT, rc.AnisotropyLevel);
                    }
                    break;
                case TextureFiltering.Trilinear:
                    GL.TexParameteri(target, GL.GL_TEXTURE_MIN_FILTER, GL.GL_LINEAR_MIPMAP_LINEAR);
                    GL.TexParameteri(target, GL.GL_TEXTURE_MAG_FILTER, GL.GL_LINEAR);
                    break;
                case TextureFiltering.Bilinear:
                    GL.TexParameteri(target, GL.GL_TEXTURE_MIN_FILTER, GL.GL_LINEAR_MIPMAP_NEAREST);
                    GL.TexParameteri(target, GL.GL_TEXTURE_MAG_FILTER, GL.GL_LINEAR);
                    break;
                case TextureFiltering.Linear:
                    GL.TexParameteri(target, GL.GL_TEXTURE_MIN_FILTER, GL.GL_LINEAR);
                    GL.TexParameteri(target, GL.GL_TEXTURE_MAG_FILTER, GL.GL_LINEAR);
                    break;
                case TextureFiltering.Nearest:
                    GL.TexParameteri(target, GL.GL_TEXTURE_MIN_FILTER, GL.GL_NEAREST);
                    GL.TexParameteri(target, GL.GL_TEXTURE_MAG_FILTER, GL.GL_NEAREST);
                    break;
            }
        }
        else
        {
            switch (filtering)
            {
                case TextureFiltering.Nearest:
                    GL.TexParameteri(target, GL.GL_TEXTURE_MIN_FILTER, GL.GL_NEAREST);
                    GL.TexParameteri(target, GL.GL_TEXTURE_MAG_FILTER, GL.GL_NEAREST);
                    break;
                default:
                    GL.TexParameteri(target, GL.GL_TEXTURE_MIN_FILTER, GL.GL_LINEAR);
                    GL.TexParameteri(target, GL.GL_TEXTURE_MAG_FILTER, GL.GL_LINEAR);
                    break;
            }
        }
    }
    public virtual void Dispose()
    {
        GL.DeleteTexture(ID);
        IsDisposed = true;
    }
}
