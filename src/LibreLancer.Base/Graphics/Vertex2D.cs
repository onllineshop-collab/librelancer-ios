using System.Numerics;
using System.Runtime.InteropServices;
using LibreLancer.Graphics.Vertices;

namespace LibreLancer.Graphics;

[StructLayout(LayoutKind.Sequential)]
struct Vertex2D : IVertexType
{
    public const int Size = 5 * sizeof(float);

    public Vector2 Position;
    public Vector2 TexCoord;
    public VertexDiffuse Color;

    public Vertex2D(Vector2 position, Vector2 texcoord, Color4 color)
    {
        Position = position;
        TexCoord = texcoord;
        Color = (VertexDiffuse)color;
    }

    public Vertex2D(Vector2 position, Vector2 texcoord, VertexDiffuse color)
    {
        Position = position;
        TexCoord = texcoord;
        Color = color;
    }

    public VertexDeclaration GetVertexDeclaration()
    {
        return new VertexDeclaration (
            Size,
            new VertexElement (VertexSlots.Position, VertexElementType.Float2, 0),
            new VertexElement (VertexSlots.Texture1, VertexElementType.Float2, sizeof(float) * 2),
            new VertexElement (VertexSlots.Color, VertexElementType.Byte4Norm, sizeof(float) * 4)
        );
    }
}
