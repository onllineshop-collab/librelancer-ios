// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Numerics;
using System.Runtime.InteropServices;

namespace LibreLancer.Graphics.Vertices;

[StructLayout(LayoutKind.Sequential)]
public struct VertexPositionNormalDiffuseTexture(Vector3 pos, Vector3 normal, VertexDiffuse diffuse, Vector2 texcoord)
    : IVertexType
{
    public Vector3 Position = pos;
    public Vector3 Normal = normal;
    public VertexDiffuse Diffuse = diffuse;
    public Vector2 TextureCoordinate = texcoord;

    public VertexDeclaration GetVertexDeclaration()
    {
        return new VertexDeclaration(
            sizeof(float) * 3 + + sizeof(float) * 3 + sizeof(int) + sizeof(float) * 2,
            new VertexElement(VertexSlots.Position, VertexElementType.Float3, 0),
            new VertexElement(VertexSlots.Normal, VertexElementType.Float3, sizeof(float) * 3),
            new VertexElement(VertexSlots.Color, VertexElementType.Byte4Norm, sizeof(float) * 6),
            new VertexElement(VertexSlots.Texture1, VertexElementType.Float2, sizeof(float) * 7)
        );
    }

    public static bool operator ==(VertexPositionNormalDiffuseTexture left, VertexPositionNormalDiffuseTexture right)
    {
        return left.Position == right.Position &&
               left.Normal == right.Normal &&
               left.Diffuse == right.Diffuse &&
               left.TextureCoordinate == right.TextureCoordinate;
    }

    public static bool operator !=(VertexPositionNormalDiffuseTexture left, VertexPositionNormalDiffuseTexture right)
    {
        return left.Position != right.Position ||
               left.Normal != right.Normal ||
               left.Diffuse != right.Diffuse ||
               left.TextureCoordinate != right.TextureCoordinate;
    }

    public override bool Equals(object? obj) => obj is VertexPositionNormalDiffuseTexture other && other == this;

    public override unsafe int GetHashCode()
    {
        fixed (VertexPositionNormalDiffuseTexture* self = &this)
        {
            return FNV1A.Hash((IntPtr) self, sizeof(float) * 8);
        }
    }
}
