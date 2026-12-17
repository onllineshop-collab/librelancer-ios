// MIT License - Copyright (c) Malte Rupprecht
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Numerics;
using System.Runtime.InteropServices;
using LibreLancer.Graphics;
using LibreLancer.Graphics.Vertices;

namespace LibreLancer.Utf.Dfm
{
	[StructLayout(LayoutKind.Sequential)]
	public struct DfmVertex : IVertexType
	{
		public Vector3 Position;
		public Vector3 Normal;
		public Vector2 Texture1;
        public Vector2 Texture2;
		public Vector4 BoneWeights;
		public byte BoneId1;
        public byte BoneId2;
        public byte BoneId3;
        public byte BoneId4;
		public DfmVertex(Vector3 pos, Vector3 normal, Vector2 texcoord1, Vector2 texcoord2, Vector4 boneWeights,  byte id1, byte id2, byte id3, byte id4)
		{
			Position = pos;
			Normal = normal;
			Texture1 = texcoord1;
            Texture2 = texcoord2;
            BoneWeights = boneWeights;
            BoneId1 = id1;
            BoneId2 = id2;
            BoneId3 = id3;
            BoneId4 = id4;
		}

		public VertexDeclaration GetVertexDeclaration()
		{
			return new VertexDeclaration(
				sizeof(float) * 3 +
                sizeof(float) * 3 +
                sizeof(float) * 2 +
                sizeof(float) * 2 +
                sizeof(float) * 4 +
                sizeof(byte) * 4,
				new VertexElement(VertexSlots.Position, VertexElementType.Float3, 0),
				new VertexElement(VertexSlots.Normal, VertexElementType.Float3, sizeof(float) * 3),
				new VertexElement(VertexSlots.Texture1, VertexElementType.Float2, sizeof(float) * 6),
                new VertexElement(VertexSlots.Texture2, VertexElementType.Float2, sizeof(float) * 8),
				new VertexElement(VertexSlots.BoneWeights, VertexElementType.Float4, sizeof(float) * 10),
				new VertexElement(VertexSlots.BoneIds, VertexElementType.Byte4, sizeof(float) * 14)
			);
		}
	}
}

