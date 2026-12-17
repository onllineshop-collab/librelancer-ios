// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading;

namespace LibreLancer.Render
{
	public class SystemLighting
    {
        private static int _idCounter = 1;
        public SystemLighting()
        {
            ID = Interlocked.Increment(ref _idCounter);
        }

        public int ID;
		public Color4 Ambient = Color4.Black;
		public List<DynamicLight> Lights = [];
		public FogModes FogMode = FogModes.None;
		public float FogDensity = 0f;
		public Color4 FogColor = Color4.Black;
		public Vector2 FogRange = Vector2.Zero;
	}
}
