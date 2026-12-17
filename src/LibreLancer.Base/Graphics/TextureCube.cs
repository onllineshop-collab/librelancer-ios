// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using LibreLancer.Graphics.Backends;

namespace LibreLancer.Graphics;

public sealed class TextureCube : Texture
{
    private readonly ITextureCube impl;
    public int Size => impl.Size;

    public TextureCube (RenderContext context, int size, int levelCount, SurfaceFormat format) :
        base(context, size, size, format, levelCount, 6)
    {
        impl = context.Backend.CreateTextureCube(size, levelCount, RealFormat);
        SetBacking(impl);
    }

    public void SetData<T>(CubeMapFace face, int level, Rectangle? rect, ReadOnlySpan<T> data)
        where T : unmanaged
    {
        impl.SetData(face, level, rect, GetConverted(Size, Size, level, data));
    }


}
