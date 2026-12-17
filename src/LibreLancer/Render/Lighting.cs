// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.IO.Hashing;
using System.Numerics;
using System.Runtime.InteropServices;
using LibreLancer.Data.GameData;

namespace LibreLancer.Render
{
	public struct Lighting
	{
		public static Lighting Empty = new() { Enabled = false };
        private byte _enabled;
        public bool Enabled
        {
            get { return _enabled == 1; }
            set { _enabled = value ? (byte)1 : (byte)0; }
        }
        public Color3f Ambient;
        public LightsArray Lights;
		public FogModes FogMode;
        public Color3f FogColor;
        public Vector2 FogRange;
        private SystemLighting? sourceLighting;

        public SystemLighting? SourceLighting
        {
            get => sourceLighting;
            set
            {
                sourceLighting = value;
                Lights.SourceID = (sourceLighting?.ID) ?? 0;
            }
        }

		public static Lighting Create()
        {
            return new Lighting
            {
                Enabled = true,
                FogColor = Color3f.White,
                FogMode = FogModes.None,
                Ambient = Color3f.Black
            };
        }
        [StructLayout(LayoutKind.Sequential)]
        public struct LightsArray : IEquatable<LightsArray>
        {
            public const int NebulaMax = 1; // Increase if we enable more than one nebula lightning

            public int SourceID;
            public int NebulaCount;
            public BitArray128 SourceEnabled;
            public InlineDirectionalLight Nebula;

            [System.Runtime.CompilerServices.InlineArray(NebulaMax)]
            public struct InlineDirectionalLight
            {
                public DirectionalLight _0;
            }
            private InlineDirectionalLight nebulaArray;

            public static bool operator ==(LightsArray left, LightsArray right)
            {
                return left.Equals(right);
            }

            public static bool operator !=(LightsArray left, LightsArray right)
            {
                return !left.Equals(right);
            }

            public bool Equals(LightsArray other)
            {
                var s = MemoryMarshal.Cast<LightsArray, byte>(new ReadOnlySpan<LightsArray>(ref this));
                var o = MemoryMarshal.Cast<LightsArray, byte>(new ReadOnlySpan<LightsArray>(ref other));
                return s.SequenceEqual(o);
            }

            public override bool Equals(object? obj)
            {
                return obj is LightsArray other && Equals(other);
            }

            public override int GetHashCode()
            {
                var s = MemoryMarshal.Cast<LightsArray, byte>(new ReadOnlySpan<LightsArray>(ref this));
                return (int)(uint)XxHash3.HashToUInt64(s);
            }
        }
	}
}

