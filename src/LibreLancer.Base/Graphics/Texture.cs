// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Runtime.InteropServices;
using System.Threading;
using LibreLancer.Graphics.Backends;
using LibreLancer.Graphics.Backends.OpenGL;

namespace LibreLancer.Graphics;

public abstract class Texture : IDisposable
{
    /// <summary>
    /// Unique identifier for the texture. Not used for GL
    /// </summary>
    public uint ID { get; private set; }
    private static uint _unique = 0;
    private RenderContext ctx;

    internal ITexture Backing = null!;

    protected readonly SurfaceFormat RealFormat;

    protected static bool IsS3TC(SurfaceFormat format) =>
        format == SurfaceFormat.Dxt1 ||
        format == SurfaceFormat.Dxt3 ||
        format == SurfaceFormat.Dxt5;

    protected static bool IsETC2(SurfaceFormat format) =>
        format == SurfaceFormat.Etc2Rgb ||
        format == SurfaceFormat.Etc2Rgba;

    /// <summary>True for any block-compressed format handled by the texture system</summary>
    protected static bool IsBlockCompressed(SurfaceFormat format) => IsS3TC(format) || IsETC2(format);

    protected internal Texture(RenderContext ctx, int width, int height,
        SurfaceFormat format, int levelCount, int surfaceCount)
    {
        this.ctx = ctx;
        ID = Interlocked.Increment(ref _unique);
        Format = RealFormat = format;

        if (IsS3TC(format) && !ctx.HasFeature(GraphicsFeature.S3TC))
        {
            // Enable emulation when S3TC hardware not available
            RealFormat = SurfaceFormat.Bgra8;
        }
        else if (IsETC2(format) && !ctx.HasFeature(GraphicsFeature.ETC2))
        {
            // Desktop GL without ETC2 (GL < 4.3): decode in software
            RealFormat = SurfaceFormat.Bgra8;
        }

        EstimatedTextureMemory = CalculateSize(width, height, RealFormat, levelCount)
                                 * surfaceCount;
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


    protected ReadOnlySpan<byte> GetConverted<T>(int texWidth, int texHeight, int level, ReadOnlySpan<T> src) where T : unmanaged
    {
        GetMipSize(level, texWidth, texHeight, out int width, out int height);
        var bytes = MemoryMarshal.Cast<T, byte>(src);
        if (RealFormat != Format)
        {
            byte[] rgba = new byte[width * height * 4];
            switch (Format)
            {
                case SurfaceFormat.Dxt1:
                    S3TC.BlockDecompressImageDXT1(width, height, bytes, rgba);
                    break;
                case SurfaceFormat.Dxt3:
                    S3TC.BlockDecompressImageDXT3(width, height, bytes, rgba);
                    break;
                case SurfaceFormat.Dxt5:
                    S3TC.BlockDecompressImageDXT5(width, height, bytes, rgba);
                    break;
                case SurfaceFormat.Etc2Rgb:
                    ETC2.BlockDecompressImageETC2RGB(width, height, bytes, rgba);
                    break;
                case SurfaceFormat.Etc2Rgba:
                    ETC2.BlockDecompressImageETC2RGBA(width, height, bytes, rgba);
                    break;
                default:
                    throw new NotImplementedException();
            }
            return rgba;
        }
        return bytes;
    }

    static int CalculateSize(int width, int height,
        SurfaceFormat format, int levelCount)
    {
        int imageSize;
        switch (format)
        {
            case SurfaceFormat.Dxt1:
            case SurfaceFormat.Dxt3:
            case SurfaceFormat.Dxt5:
            case SurfaceFormat.Rgtc1:
            case SurfaceFormat.Rgtc2:
            case SurfaceFormat.Etc2Rgb:
            case SurfaceFormat.Etc2Rgba:
                imageSize = ((width + 3) / 4) * ((height + 3) / 4) * format.GetSize();
                break;
            default:
                imageSize = width * height * format.GetSizeEstimate();
                break;
        }
        return levelCount > 1 ? (int)(imageSize * 1.33f) : imageSize;
    }

    protected void SetBacking(ITexture implementation) => Backing = implementation;

    public SurfaceFormat Format { get; private set; }

    public int EstimatedTextureMemory { get; private set; }
    public int LevelCount { get; private set; }

    public bool IsDisposed => Backing.IsDisposed;

    public void Dispose()
    {
        ctx.TextureFreed(this);
        Backing.Dispose();
    }
}
