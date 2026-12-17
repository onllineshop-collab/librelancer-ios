using System;

namespace LibreLancer.Graphics.Backends;

static class EnumExtensions
{
    public static int GetArrayLength(this PrimitiveTypes primitiveType, int primitiveCount)
    {
        switch (primitiveType)
        {
            case PrimitiveTypes.LineList:
                return primitiveCount * 2;
            case PrimitiveTypes.TriangleList:
                return primitiveCount * 3;
            case PrimitiveTypes.TriangleStrip:
                return 3 + (primitiveCount - 1);
            case PrimitiveTypes.Points:
            case PrimitiveTypes.LineStrip:
                return primitiveCount;
        }
        throw new ArgumentException();
    }

    public static int GetSizeEstimate(this SurfaceFormat format)
    {
        switch (format)
        {
            case SurfaceFormat.Vector4:
                return 16;
            case SurfaceFormat.Vector2:
            case SurfaceFormat.Rgba64:
                return 8;
            case SurfaceFormat.Single:
            case SurfaceFormat.Rg32:
            case SurfaceFormat.NormalizedByte4:
            case SurfaceFormat.Rgba1010102:
            case SurfaceFormat.Bgra8:
            case SurfaceFormat.Depth:
                return 4;
            case SurfaceFormat.NormalizedByte2:
            case SurfaceFormat.Bgr565:
            case SurfaceFormat.Bgra4444:
            case SurfaceFormat.Bgra5551:
                return 2;
            case SurfaceFormat.R8:
                return 1;

            default:
                throw new InvalidOperationException();
        }
    }
}
