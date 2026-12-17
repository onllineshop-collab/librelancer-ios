// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System.Numerics;
using System.Runtime.InteropServices;

namespace LibreLancer.Graphics.Vertices;

[StructLayout(LayoutKind.Sequential)]
public struct VertexPositionNormalTexture : IVertexType
{
    public Vector3 Position;
    public Vector3 Normal;
    public Vector2 TextureCoordinate;

    public VertexPositionNormalTexture(Vector3 pos, Vector3 normal, Vector2 texcoord)
    {
        Position = pos;
        Normal = normal;
        TextureCoordinate = texcoord;
    }

    public VertexDeclaration GetVertexDeclaration()
    {
        return new VertexDeclaration (
            sizeof(float) * 3 + sizeof(float) * 3 + sizeof(float) * 2,
            new VertexElement (VertexSlots.Position, VertexElementType.Float3, 0),
            new VertexElement (VertexSlots.Normal, VertexElementType.Float3, sizeof(float) * 3),
            new VertexElement (VertexSlots.Texture1, VertexElementType.Float2, sizeof(float) * 6)
        );
    }
}
