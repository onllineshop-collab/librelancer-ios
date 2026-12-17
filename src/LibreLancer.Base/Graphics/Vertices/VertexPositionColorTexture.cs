// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System.Numerics;
using System.Runtime.InteropServices;

namespace LibreLancer.Graphics.Vertices;

[StructLayout(LayoutKind.Sequential)]
public struct VertexPositionColorTexture : IVertexType
{
    public Vector3 Position;
    public Vector2 TextureCoordinate;
    public VertexDiffuse Color;

    public VertexPositionColorTexture(Vector3 pos, Color4 color, Vector2 texcoord)
    {
        Position = pos;
        Color = (VertexDiffuse)color;
        TextureCoordinate = texcoord;
    }

    public VertexDeclaration GetVertexDeclaration()
    {
        return new VertexDeclaration(
            sizeof(float) * 6,
            new VertexElement(VertexSlots.Position, VertexElementType.Float3, 0),
            new VertexElement(VertexSlots.Texture1, VertexElementType.Float2, sizeof(float) * 3),
            new VertexElement(VertexSlots.Color, VertexElementType.Byte4Norm, sizeof(float) * 5)
        );
    }
}
