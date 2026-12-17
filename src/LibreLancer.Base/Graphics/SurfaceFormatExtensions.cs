// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;

namespace LibreLancer.Graphics;

internal static class SurfaceFormatExtensions
{
    internal static int GetSize(this SurfaceFormat format)
    {
        switch (format)
        {
            case SurfaceFormat.Dxt1:
            case SurfaceFormat.Rgtc1:
            case SurfaceFormat.Etc2Rgb:
                return 8;
            case SurfaceFormat.Dxt3:
            case SurfaceFormat.Dxt5:
            case SurfaceFormat.Rgtc2:
            case SurfaceFormat.Etc2Rgba:
                return 16;
            default:
                throw new InvalidOperationException();
        }
    }
}
