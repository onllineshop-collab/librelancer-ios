// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System.Numerics;
using System.Runtime.InteropServices;

namespace LibreLancer.Graphics.Vertices
{
    [StructLayout(LayoutKind.Sequential)]
    public struct VertexPositionColor : IVertexType
    {
        public Vector3 Position;
        public Color4 Color;

        public VertexPositionColor(Vector3 pos, Color4 color)
        {
            Position = pos;
            Color = color;
        }

        public VertexDeclaration GetVertexDeclaration()
        {
            return new VertexDeclaration(
                sizeof(float) * 3 + sizeof(float) * 4,
                new VertexElement(VertexSlots.Position, VertexElementType.Float3, 0),
                new VertexElement(VertexSlots.Color, VertexElementType.Float4, sizeof(float) * 3)
            );
        }
    }
}
