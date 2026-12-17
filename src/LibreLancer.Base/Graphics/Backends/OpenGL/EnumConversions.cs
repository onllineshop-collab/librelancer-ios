using System;
using LibreLancer.Graphics.Vertices;

namespace LibreLancer.Graphics.Backends.OpenGL;

internal static class EnumConversions
{
    public static int ToGL(this CubeMapFace face)
    {
        switch (face)
        {
            case CubeMapFace.PositiveX:
                return GL.GL_TEXTURE_CUBE_MAP_POSITIVE_X;
            case CubeMapFace.PositiveY:
                return GL.GL_TEXTURE_CUBE_MAP_POSITIVE_Y;
            case CubeMapFace.PositiveZ:
                return GL.GL_TEXTURE_CUBE_MAP_POSITIVE_Z;
            case CubeMapFace.NegativeX:
                return GL.GL_TEXTURE_CUBE_MAP_NEGATIVE_X;
            case CubeMapFace.NegativeY:
                return GL.GL_TEXTURE_CUBE_MAP_NEGATIVE_Y;
            case CubeMapFace.NegativeZ:
                return GL.GL_TEXTURE_CUBE_MAP_NEGATIVE_Z;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    public static int ToGL(this WrapMode wrap) => wrap switch
    {
        WrapMode.ClampToEdge => GL.GL_CLAMP_TO_EDGE,
        WrapMode.MirroredRepeat => GL.GL_MIRRORED_REPEAT,
        WrapMode.Repeat => GL.GL_REPEAT,
        _ => throw new ArgumentOutOfRangeException(nameof(wrap), wrap, null)
    };

    public static int ToGL(this DepthFunction depth) => depth switch
    {
        DepthFunction.Less => GL.GL_LESS,
        DepthFunction.LessEqual => GL.GL_LEQUAL,
        _ => throw new ArgumentOutOfRangeException(nameof(depth))
    };

    internal static (int Elements, int Type, bool Normalized, bool Integer) GetGLElement(this VertexElement element)
        => element.Type switch
    {
        VertexElementType.Int => (1, GL.GL_INT, false, true),
        VertexElementType.Int2 => (2, GL.GL_INT, false, true),
        VertexElementType.Int3 => (3, GL.GL_INT, false, true),
        VertexElementType.Int4 => (4, GL.GL_INT, false, true),
        VertexElementType.Uint => (1, GL.GL_UNSIGNED_INT, false, true),
        VertexElementType.Uint2 => (2, GL.GL_UNSIGNED_INT, false, true),
        VertexElementType.Uint3 => (3, GL.GL_UNSIGNED_INT, false, true),
        VertexElementType.Uint4 => (4, GL.GL_UNSIGNED_INT, false, true),
        VertexElementType.Float => (1, GL.GL_FLOAT, false, false),
        VertexElementType.Float2 => (2, GL.GL_FLOAT, false, false),
        VertexElementType.Float3 => (3, GL.GL_FLOAT, false, false),
        VertexElementType.Float4 => (4, GL.GL_FLOAT, false, false),
        VertexElementType.SByte2 => (2, GL.GL_BYTE, false, true),
        VertexElementType.SByte4 => (4, GL.GL_BYTE, false, true),
        VertexElementType.Byte2 => (2, GL.GL_UNSIGNED_BYTE, false, true),
        VertexElementType.Byte4 => (4, GL.GL_UNSIGNED_BYTE, false, true),
        VertexElementType.SByte2Norm => (2, GL.GL_BYTE, true, false),
        VertexElementType.SByte4Norm => (4, GL.GL_BYTE, true, false),
        VertexElementType.Byte2Norm => (2, GL.GL_UNSIGNED_BYTE, true, false),
        VertexElementType.Byte4Norm => (4, GL.GL_UNSIGNED_BYTE, true, false),
        VertexElementType.Short2 =>  (2, GL.GL_SHORT, false, true),
        VertexElementType.Short4 => (4, GL.GL_SHORT, false, true),
        VertexElementType.Ushort2 => (2, GL.GL_UNSIGNED_SHORT, false, true),
        VertexElementType.Ushort4 => (4, GL.GL_UNSIGNED_SHORT, false, true),
        VertexElementType.Short2Norm => (2, GL.GL_SHORT, true, false),
        VertexElementType.Short4Norm => (4, GL.GL_SHORT, true, false),
        VertexElementType.Ushort2Norm => (2, GL.GL_UNSIGNED_BYTE, true, false),
        VertexElementType.Ushort4Norm => (4, GL.GL_UNSIGNED_SHORT, true, false),
        _ => throw new ArgumentOutOfRangeException()
    };

    internal static void GetGLFormat(this SurfaceFormat format,
        out int glInternalFormat,
        out int glFormat,
        out int glType)
    {
        glInternalFormat = GL.GL_RGBA;
        glFormat = GL.GL_RGBA;
        glType = GL.GL_UNSIGNED_BYTE;

        switch (format)
        {
            case SurfaceFormat.Bgra8:
                if (GL.GLES && GL.Extensions.BGRA)
                {
                    // GL_EXT_texture_format_BGRA8888: BGRA is a first-class format
                    glInternalFormat = GL.GL_BGRA;
                    glFormat = GL.GL_BGRA;
                }
                else if (GL.GLES)
                {
                    // No BGRA extension: GLTexture.ConvertData swizzles the upload to RGBA
                    glInternalFormat = GL.GL_RGBA;
                    glFormat = GL.GL_RGBA;
                }
                else
                {
                    glInternalFormat = GL.GL_RGBA;
                    glFormat = GL.GL_BGRA;
                }
                glType = GL.GL_UNSIGNED_BYTE;
                break;
            case SurfaceFormat.R8:
                glInternalFormat = GL.GL_R8;
                glFormat = GL.GL_RED;
                glType = GL.GL_UNSIGNED_BYTE;
                break;
            case SurfaceFormat.Bgr565:
                glInternalFormat = GL.GL_RGB;
                glFormat = GL.GL_RGB;
                glType = GL.GL_UNSIGNED_SHORT_5_6_5;
                break;
            case SurfaceFormat.Depth:
                if (GL.GLES)
                {
                    glInternalFormat = GL.GL_DEPTH_COMPONENT24;
                    glFormat = GL.GL_DEPTH_COMPONENT;
                    glType = GL.GL_UNSIGNED_INT;
                }
                else
                {
                    glInternalFormat = GL.GL_DEPTH_COMPONENT;
                    glFormat = GL.GL_DEPTH_COMPONENT;
                    glType = GL.GL_FLOAT;
                }
                break;
            case SurfaceFormat.Bgra4444:
                glInternalFormat = GL.GL_RGBA4;
                glFormat = GL.GL_RGBA;
                glType = GL.GL_UNSIGNED_SHORT_4_4_4_4;
                break;
            case SurfaceFormat.Bgra5551:
                glInternalFormat = GL.GL_RGB5_A1;
                glFormat = GL.GL_RGBA;
                //converted internally. reverse not supported on GLES
                glType = GL.GL_UNSIGNED_SHORT_5_5_5_1;
                break;
            /*case SurfaceFormat.Alpha8: luminance removed in GL 3.1
                glInternalFormat = PixelInternalFormat.Luminance;
                glFormat = PixelFormat.Luminance;
                glType = PixelType.UnsignedByte;
                break;*/
            case SurfaceFormat.Dxt1:
                glInternalFormat = GL.GL_COMPRESSED_RGBA_S3TC_DXT1_EXT;
                glFormat = GL.GL_NUM_COMPRESSED_TEXTURE_FORMATS;
                break;
            case SurfaceFormat.Dxt3:
                glInternalFormat = GL.GL_COMPRESSED_RGBA_S3TC_DXT3_EXT;
                glFormat = GL.GL_NUM_COMPRESSED_TEXTURE_FORMATS;
                break;
            case SurfaceFormat.Dxt5:
                glInternalFormat = GL.GL_COMPRESSED_RGBA_S3TC_DXT5_EXT;
                glFormat = GL.GL_NUM_COMPRESSED_TEXTURE_FORMATS;
                break;
            case SurfaceFormat.Rgtc1:
                glInternalFormat = GL.GL_COMPRESSED_RED_RGTC1_EXT;
                glFormat = GL.GL_NUM_COMPRESSED_TEXTURE_FORMATS;
                break;
            case SurfaceFormat.Rgtc2:
                glInternalFormat = GL.GL_COMPRESSED_RED_GREEN_RGTC2_EXT;
                glFormat = GL.GL_NUM_COMPRESSED_TEXTURE_FORMATS;
                break;
            case SurfaceFormat.Etc2Rgb:
                glInternalFormat = 0x9274; // GL_COMPRESSED_RGB8_ETC2 (OpenGL ES 3.0 core)
                glFormat = GL.GL_NUM_COMPRESSED_TEXTURE_FORMATS;
                break;
            case SurfaceFormat.Etc2Rgba:
                glInternalFormat = 0x9278; // GL_COMPRESSED_RGBA8_ETC2_EAC (OpenGL ES 3.0 core)
                glFormat = GL.GL_NUM_COMPRESSED_TEXTURE_FORMATS;
                break;

            case SurfaceFormat.Single:
                glInternalFormat = GL.GL_R32F;
                glFormat = GL.GL_RED;
                glType = GL.GL_FLOAT;
                break;

            case SurfaceFormat.Vector2:
                glInternalFormat = GL.GL_RG32F;
                glFormat = GL.GL_RG;
                glType = GL.GL_FLOAT;
                break;

            case SurfaceFormat.Vector4:
                glInternalFormat = GL.GL_RGBA32F;
                glFormat = GL.GL_RGBA;
                glType = GL.GL_FLOAT;
                break;

            case SurfaceFormat.NormalizedByte2:
                glInternalFormat = GL.GL_RG8I;
                glFormat = GL.GL_RG;
                glType = GL.GL_BYTE;
                break;

            case SurfaceFormat.NormalizedByte4:
                glInternalFormat = GL.GL_RGBA8I;
                glFormat = GL.GL_RGBA;
                glType = GL.GL_BYTE;
                break;

            case SurfaceFormat.Rg32:
                glInternalFormat = GL.GL_RG16UI;
                glFormat = GL.GL_RG;
                glType = GL.GL_UNSIGNED_SHORT;
                break;

            case SurfaceFormat.Rgba64:
                glInternalFormat = GL.GL_RGBA16UI;
                glFormat = GL.GL_RGBA;
                glType = GL.GL_UNSIGNED_SHORT;
                break;

            case SurfaceFormat.Rgba1010102:
                if (GL.GLES)
                {
                    glInternalFormat = 0x8059; // GL_RGB10_A2
                    glFormat = GL.GL_RGBA;
                    glType = 0x8368; // GL_UNSIGNED_INT_2_10_10_10_REV
                }
                else
                {
                    glInternalFormat = GL.GL_RGB10_A2UI;
                    glFormat = GL.GL_RGBA;
                    glType = GL.GL_UNSIGNED_INT_10_10_10_2;
                }
                break;

            default:
                throw new NotSupportedException();
        }
    }

    public static int GLType(this PrimitiveTypes type)
    {
        switch (type)
        {
            case PrimitiveTypes.LineList:
                return GL.GL_LINES;
            case PrimitiveTypes.TriangleList:
                return GL.GL_TRIANGLES;
            case PrimitiveTypes.TriangleStrip:
                return GL.GL_TRIANGLE_STRIP;
            case PrimitiveTypes.LineStrip:
                return GL.GL_LINE_STRIP;
            case PrimitiveTypes.Points:
                return GL.GL_POINTS;
        }
        throw new ArgumentException();
    }
}
