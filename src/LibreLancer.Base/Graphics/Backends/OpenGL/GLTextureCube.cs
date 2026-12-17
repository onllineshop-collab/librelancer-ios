// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Runtime.InteropServices;

namespace LibreLancer.Graphics.Backends.OpenGL;

internal sealed class GLTextureCube : GLTexture, ITextureCube
{
    public int Size { get; private set; }

    private int glInternalFormat;
    private int glFormat;
    private int glType;

    private WrapMode modeS = 0;
    private WrapMode modeT = 0;

    public GLTextureCube (GLRenderContext ctx, int size, int levelCount, SurfaceFormat format) : base(ctx)
    {
        ID = GL.GenTexture();
        Size = size;
        Format = format;
        Format.GetGLFormat(out glInternalFormat, out glFormat, out glType);
        LevelCount = levelCount;
        //Bind the new TextureCube
        BindForModify(0);
        // set level count
        GL.TexParameteri(GL.GL_TEXTURE_CUBE_MAP, GL.GL_TEXTURE_MAX_LEVEL, levelCount - 1);
        //enable filtering
        GL.TexParameteri(GL.GL_TEXTURE_CUBE_MAP, GL.GL_TEXTURE_MIN_FILTER, GL.GL_LINEAR);
        GL.TexParameteri(GL.GL_TEXTURE_CUBE_MAP, GL.GL_TEXTURE_MAG_FILTER, GL.GL_LINEAR);
        //initialise
        if (glFormat == GL.GL_NUM_COMPRESSED_TEXTURE_FORMATS)
        {
            int imageSize = 0;
            if (SupportsCompressed(Format))
            {
                switch (Format)
                {
                    case SurfaceFormat.Dxt1:
                    case SurfaceFormat.Dxt3:
                    case SurfaceFormat.Dxt5:
                    case SurfaceFormat.Etc2Rgb:
                    case SurfaceFormat.Etc2Rgba:
                        imageSize = ((size + 3) / 4) * ((size + 3) / 4) * format.GetSize();
                        break;
                    default:
                        throw new NotSupportedException();
                }
            }

            for (int i = 0; i < 6; i++)
            {
                var target = ((CubeMapFace)i).ToGL();
                if (SupportsCompressed(Format))
                {
                    GL.CompressedTexImage2D(target, 0, glInternalFormat,
                        size, size, 0,
                        imageSize, IntPtr.Zero);
                }
                else
                {
                    GL.TexImage2D(target, 0,
                        GL.GL_RGBA,
                        size, size, 0,
                        GL.GL_RGBA, GL.GL_UNSIGNED_BYTE, IntPtr.Zero);
                }

            }
        }
        else
        {
            for (int i = 0; i < 6; i++)
            {
                var target = ((CubeMapFace)i).ToGL();
                GL.TexImage2D(target, 0, glInternalFormat,
                    size, size, 0, glFormat, glType, IntPtr.Zero);
            }
        }
    }


    public unsafe void SetData(CubeMapFace face, int level, Rectangle? rect, ReadOnlySpan<byte> data)
    {
        int target = face.ToGL();
        BindForModify(0);
        GetMipSize (level, Size, Size, out int w, out int h);
        data = ConvertData(data, w, h); //Bgra5551 handling
        if(Format == SurfaceFormat.R8)
            GL.PixelStorei(GL.GL_UNPACK_ALIGNMENT, 1);
        if (glFormat == GL.GL_NUM_COMPRESSED_TEXTURE_FORMATS)
        {
            fixed (byte* ptr = data)
            {
                GL.CompressedTexImage2D(target, level, glInternalFormat,
                    w, h, 0, data.Length, (IntPtr)ptr);
            }
        }
        else
        {
            int x = 0;
            int y = 0;
            if (rect.HasValue)
            {
                x = rect.Value.X;
                y = rect.Value.Y;
                w = rect.Value.Width;
                h = rect.Value.Height;
                fixed (byte* ptr = data)
                {
                    GL.TexSubImage2D (target, level, x, y, w, h, glFormat, glType,
                        (IntPtr)ptr);
                }
            }
            else
            {
                fixed (byte* ptr = data)
                {
                    GL.TexImage2D(target, level, glInternalFormat, w, h, 0, glFormat, glType, (IntPtr)ptr);
                }
            }
        }
        if(Format == SurfaceFormat.R8)
            GL.PixelStorei(GL.GL_UNPACK_ALIGNMENT, 4);
    }

    protected override void BindForModify(int unit)
        => GLBind.BindTextureForModify(unit, GL.GL_TEXTURE_CUBE_MAP, ID);

    public override void SetSamplerState(int unit, SamplerState samplerState)
    {
        if (samplerState.WrapS != modeS)
        {
            BindForModify(unit);
            GL.TexParameteri (GL.GL_TEXTURE_CUBE_MAP, GL.GL_TEXTURE_WRAP_S, samplerState.WrapS.ToGL());
            modeS = samplerState.WrapS;
        }
        if (samplerState.WrapT != modeT)
        {
            BindForModify(unit);
            GL.TexParameteri (GL.GL_TEXTURE_CUBE_MAP, GL.GL_TEXTURE_WRAP_T, samplerState.WrapT.ToGL());
            modeT = samplerState.WrapT;
        }
        SetTargetFiltering(unit, GL.GL_TEXTURE_CUBE_MAP, samplerState.Filtering);
    }

    public override void BindTo(int unit)
    {
        if(IsDisposed) throw new ObjectDisposedException("TextureCube");
        GLBind.BindTexture(unit, GL.GL_TEXTURE_CUBE_MAP, ID);
    }
}
