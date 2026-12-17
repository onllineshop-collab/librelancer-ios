// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System.IO;
using System.Numerics;
using System.Runtime.InteropServices;

namespace LibreLancer.Graphics.Vertices;

[StructLayout(LayoutKind.Sequential)]
public struct VertexPositionNormal : IVertexType
{
    public Vector3 Position;
    public Vector3 Normal;

    public VertexPositionNormal(Vector3 position, Vector3 normal)
    {
        Position = position;
        Normal = normal;
    }

    public VertexDeclaration GetVertexDeclaration()
    {
        return new VertexDeclaration (
            sizeof(float) * 3 + sizeof(float) * 3,
            new VertexElement (VertexSlots.Position, VertexElementType.Float3, 0),
            new VertexElement (VertexSlots.Normal, VertexElementType.Float3, sizeof(float) * 3)
        );
    }
}
