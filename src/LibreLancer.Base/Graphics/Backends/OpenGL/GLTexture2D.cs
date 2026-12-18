// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace LibreLancer.Graphics.Backends.OpenGL;

internal sealed class GLTexture2D : GLTexture, ITexture2D
{
    public int Width { get; private set; }
    public int Height { get; private set; }
    public bool WithAlpha { get; set; } = true;
    public bool Dxt1 { get; set; } = false;

    private int glInternalFormat;
    private int glFormat;
    private int glType;
    private GLRenderContext rc = null!;

    private WrapMode modeS = (WrapMode)(-1);
    private WrapMode modeT = (WrapMode)(-1);

    public GLTexture2D(GLRenderContext rc, int width, int height, int levelCount, SurfaceFormat format) : base(rc)
    {
        this.rc = rc;
        Width = width;
        Height = height;
        Format = format;
        Format.GetGLFormat(out glInternalFormat, out glFormat, out glType);
        LevelCount = levelCount;
        //Bind the new Texture2D
        GLBind.Trash();
        ID = GL.GenTexture();
        BindForModify(0);
        //initialise the texture data
        GL.TexParameteri(GL.GL_TEXTURE_2D, GL.GL_TEXTURE_MAX_LEVEL, levelCount - 1);
        var imageSize = 0;
        Dxt1 = format == SurfaceFormat.Dxt1;
        if (glFormat == GL.GL_NUM_COMPRESSED_TEXTURE_FORMATS)
        {
            if (SupportsCompressed(Format))
            {
                switch (Format)
                {
                    case SurfaceFormat.Dxt1:
                    case SurfaceFormat.Dxt3:
                    case SurfaceFormat.Dxt5:
                    case SurfaceFormat.Rgtc1:
                    case SurfaceFormat.Rgtc2:
                    case SurfaceFormat.Etc2Rgb:
                    case SurfaceFormat.Etc2Rgba:
                        imageSize = ((Width + 3) / 4) * ((Height + 3) / 4) * format.GetSize();
                        break;
                    default:
                        throw new NotSupportedException();
                }
                GL.CompressedTexImage2D(GL.GL_TEXTURE_2D, 0, glInternalFormat,
                    Width, Height, 0,
                    imageSize, IntPtr.Zero);
            }
            else
            {
                imageSize = Width * Height * 4;
                GL.TexImage2D(GL.GL_TEXTURE_2D, 0,
                    GL.GL_RGBA,
                    Width, Height, 0,
                    GL.GL_RGBA, GL.GL_UNSIGNED_BYTE, IntPtr.Zero);
            }
        }
        else {
            GL.TexImage2D(GL.GL_TEXTURE_2D, 0,
                glInternalFormat,
                Width, Height, 0,
                glFormat, glType, IntPtr.Zero);
        }
        //enable filtering
        GL.TexParameteri(GL.GL_TEXTURE_2D, GL.GL_TEXTURE_MIN_FILTER, GL.GL_LINEAR);
        GL.TexParameteri(GL.GL_TEXTURE_2D, GL.GL_TEXTURE_MAG_FILTER, GL.GL_LINEAR);
    }

    public override void SetSamplerState(int unit, SamplerState samplerState)
    {
        if (samplerState.WrapS != modeS)
        {
            BindForModify(unit);
            GL.TexParameteri (GL.GL_TEXTURE_2D, GL.GL_TEXTURE_WRAP_S, samplerState.WrapS.ToGL());
            modeS = samplerState.WrapS;
        }
        if (samplerState.WrapT != modeT)
        {
            BindForModify(unit);
            GL.TexParameteri (GL.GL_TEXTURE_2D, GL.GL_TEXTURE_WRAP_T, samplerState.WrapT.ToGL());
            modeT = samplerState.WrapT;
        }
        SetTargetFiltering(unit, GL.GL_TEXTURE_2D, samplerState.Filtering);
    }


    protected override void BindForModify(int unit)
        => GLBind.BindTextureForModify(unit, GL.GL_TEXTURE_2D, ID);

    public override void BindTo(int unit)
    {
        if(IsDisposed) throw new ObjectDisposedException("Texture2D");
        GLBind.BindTexture(unit, GL.GL_TEXTURE_2D, ID);
    }

    // GLES has no guaranteed BGRA readback: read RGBA and swap channels on the CPU
    private bool BgraReadSwizzle => GL.GLES && glFormat == GL.GL_BGRA;
    private int ReadFormat => BgraReadSwizzle ? GL.GL_RGBA : glFormat;

    private static unsafe void SwizzleRgbaToBgra(byte[] data, int pixels)
    {
        fixed (byte* p = data)
        {
            for (int i = 0; i < pixels; i++)
            {
                var r = p[i * 4];
                p[i * 4] = p[i * 4 + 2];
                p[i * 4 + 2] = r;
            }
        }
    }

    public Task<byte[]> GetDataAsync()
    {
        var sz = Width * Height * Format.GetSizeEstimate();
        if (!GL.Extensions.Sync)
        {
            //Fallback when GL_ARB_sync is not supported
            var regBytes = new byte[sz];
            GetData(regBytes);
            return Task.FromResult(regBytes);
        }
        var pbo = GL.GenBuffer();
        var fbo = GL.GenFramebuffer();
        GL.BindFramebuffer(GL.GL_FRAMEBUFFER, fbo);
        GL.FramebufferTexture2D(GL.GL_FRAMEBUFFER, GL.GL_COLOR_ATTACHMENT0, GL.GL_TEXTURE_2D, ID, 0);
        GL.BindBuffer(GL.GL_PIXEL_PACK_BUFFER, pbo);
        GL.BufferData(GL.GL_PIXEL_PACK_BUFFER, (IntPtr)sz, IntPtr.Zero, GL.GL_STREAM_READ);
        GL.ReadPixels(0,0, Width, Height, ReadFormat, glType, IntPtr.Zero);
        GL.DeleteFramebuffer(fbo);
        GL.BindBuffer(GL.GL_PIXEL_PACK_BUFFER, 0);
        if (rc.CurrentTarget == null)
            GL.BindFramebuffer(GL.GL_FRAMEBUFFER, GL.ScreenFramebuffer);
        else
            ((GLRenderTarget)rc.CurrentTarget).BindFramebuffer();
        var ts = new TaskCompletionSource<byte[]>();
        GL.Flush();
        var sync = GL.FenceSync(GL.GL_SYNC_GPU_COMMANDS_COMPLETE, 0);
        var swizzle = BgraReadSwizzle;
        rc?.AddFence(sync, () =>
        {
            GL.BindBuffer(GL.GL_PIXEL_PACK_BUFFER, pbo);
            var ptr = GL.MapBufferRange(GL.GL_PIXEL_PACK_BUFFER, IntPtr.Zero, sz, GL.GL_MAP_READ_BIT);
            var bytes = new byte[sz];
            Marshal.Copy(ptr, bytes, 0, sz);
            GL.UnmapBuffer(GL.GL_PIXEL_PACK_BUFFER);
            GL.BindBuffer(GL.GL_PIXEL_PACK_BUFFER, 0);
            GL.DeleteBuffer(pbo);
            if (swizzle)
                SwizzleRgbaToBgra(bytes, Width * Height);
            ts.SetResult(bytes);
        });
        return ts.Task;
    }

    public unsafe void GetData<T>(T[] data) where T : struct
    {
        if (glFormat == GL.GL_NUM_COMPRESSED_TEXTURE_FORMATS)
        {
            throw new NotImplementedException();
        }
        else {
            var handle = GCHandle.Alloc(data, GCHandleType.Pinned);
            BindForModify(0);
            if (GL.GLES)
            {
                var fbo = GL.GenFramebuffer();
                GL.BindFramebuffer(GL.GL_FRAMEBUFFER, fbo);
                GL.FramebufferTexture2D(GL.GL_FRAMEBUFFER, GL.GL_COLOR_ATTACHMENT0, GL.GL_TEXTURE_2D, ID, 0);
                if (BgraReadSwizzle)
                {
                    var pixels = Width * Height;
                    var tmp = new byte[pixels * 4];
                    fixed (byte* p = tmp)
                        GL.ReadPixels(0, 0, Width, Height, GL.GL_RGBA, GL.GL_UNSIGNED_BYTE, (IntPtr)p);
                    SwizzleRgbaToBgra(tmp, pixels);
                    var dst = (byte*)handle.AddrOfPinnedObject();
                    fixed (byte* p = tmp)
                        Buffer.MemoryCopy(p, dst, pixels * 4, pixels * 4);
                }
                else
                {
                    GL.ReadPixels(0, 0, Width, Height, glFormat, glType, handle.AddrOfPinnedObject());
                }
                if (rc.CurrentTarget != null)
                    ((GLRenderTarget)rc.CurrentTarget).BindFramebuffer();
                else
                    GL.BindFramebuffer(GL.GL_FRAMEBUFFER, GL.ScreenFramebuffer);
                GL.DeleteFramebuffer(fbo);
            }
            else
            {

                GL.GetTexImage(
                    GL.GL_TEXTURE_2D,
                    0,
                    glFormat,
                    glType,
                    handle.AddrOfPinnedObject()
                );

            }
            handle.Free();
        }
    }

    public unsafe void SetData(int level, Rectangle? rect, ReadOnlySpan<byte> data)
    {
        BindForModify(0);
        GetMipSize (level, Width, Height, out int w, out int h);
        int x = 0;
        int y = 0;
        if (rect.HasValue)
        {
            x = rect.Value.X;
            y = rect.Value.Y;
            w = rect.Value.Width;
            h = rect.Value.Height;
        }
        data = ConvertData(data, w, h); //Bgra5551/swizzle handling uses the updated region size
        if(Format == SurfaceFormat.R8)
            GL.PixelStorei(GL.GL_UNPACK_ALIGNMENT, 1);
        if (glFormat == GL.GL_NUM_COMPRESSED_TEXTURE_FORMATS)
        {
            fixed (byte* ptr = data)
            {
                GL.CompressedTexImage2D(GL.GL_TEXTURE_2D, level, glInternalFormat,
                    w, h, 0, data.Length, (IntPtr)ptr);
            }
        }
        else
        {
            if (rect.HasValue)
            {
                fixed (byte* ptr = data)
                {
                    GL.TexSubImage2D (GL.GL_TEXTURE_2D, level, x, y, w, h, glFormat, glType,
                        (IntPtr)ptr);
                }
            }
            else
            {
                fixed (byte* ptr = data)
                {
                    GL.TexImage2D(GL.GL_TEXTURE_2D, level, glInternalFormat, w, h, 0, glFormat, glType, (IntPtr)ptr);
                }
            }
        }
        if(Format == SurfaceFormat.R8)
            GL.PixelStorei(GL.GL_UNPACK_ALIGNMENT, 4);
    }
}
