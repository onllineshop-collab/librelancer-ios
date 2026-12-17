// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Threading.Tasks;
using LibreLancer.Graphics.Backends;

namespace LibreLancer.Graphics;

public class Texture2D : Texture
{
    internal ITexture2D Backing = null!;
    public int Width => Backing.Width;
    public int Height => Backing.Height;
    public bool WithAlpha { get; set; }

    public Texture2D(RenderContext context, int width, int height, int levelCount = 1, SurfaceFormat format = SurfaceFormat.Bgra8)
    : base(context, width, height, format, levelCount, 1)
    {
        Backing = context.Backend.CreateTexture2D(width, height, levelCount, RealFormat);
        SetBacking(Backing);
    }

    internal Texture2D(ITexture2D backing, RenderContext context)
        : base(context, backing.Width, backing.Height, backing.Format, backing.LevelCount, 1)
    {
        Backing = backing;
        SetBacking(backing);
    }

    public Task<byte[]> GetDataAsync()
    {
        if (IsBlockCompressed(Format))
            throw new InvalidOperationException("S3TC textures cannot be downloaded");
        return Backing.GetDataAsync();
    }

    public void GetData<T>(T[] data) where T : struct
    {
        if (IsBlockCompressed(Format))
            throw new InvalidOperationException("S3TC textures cannot be downloaded");
        Backing.GetData(data);
    }

    public void SetData<T>(int level, Rectangle? rect, ReadOnlySpan<T> data) where T : unmanaged
    {
        if (data.Length == 0)
            return;
        if (rect != null)
        {
            if (rect.Value.Width < 1 || rect.Value.Height < 1)
                return;
        }
        Backing.SetData(level, rect, GetConverted(Width, Height, level, data));
    }

    public void SetData<T>(ReadOnlySpan<T> data) where T : unmanaged =>
        SetData(0, null, data);

    public void SetData<T>(T[] data) where T : unmanaged =>
        SetData(0, null, data);
}
