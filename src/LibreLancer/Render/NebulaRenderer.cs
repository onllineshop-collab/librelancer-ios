// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using LibreLancer.Data;
using LibreLancer.Data.GameData.World;
using LibreLancer.Graphics;
using LibreLancer.Render.Materials;
using LibreLancer.Resources;

namespace LibreLancer.Render
{
	public class NebulaRenderer
	{
		public Nebula Nebula;
        private Random rand;
        private Billboards billboards;
        private List<ExteriorPuff> Exterior = [];
        private List<CloudRenderer> Interior = [];
        private SystemRenderer sysr;
        private TexturePanelCollection sprites;

        private int puffId = 0;
        private int puffsIdx = -1;
        private VertexBillboardColor2[] puffVertices = [];

        private double dynLightningTimer = 0.0;
        private bool dynLightningActive = false;
        private Vector3 dynamicLightningDirection = Vector3.UnitZ;

        private double cldLightningTimer = 0.0;
        private bool cldLightningActive = false;

        private uint noiseFrame;
        private uint seed;


		public NebulaRenderer(Nebula n, Game g, SystemRenderer sysr)
		{
			Nebula = n;
            billboards = g.GetService<Billboards>()!;
            this.sysr = sysr;
            sprites = new TexturePanelCollection();
            seed = CrcTool.FLModelCrc(Nebula.Zone!.Nickname);
            foreach (var f in n.TexturePanels)
            {
                f.Load(sysr.ResourceManager);
                sprites.AddFile(f);
            }

            rand = new Random();

			GenerateExteriorPuffs();
            ResetInteriorPuffs();
			// Set Timers
			dynLightningTimer = -Nebula.DynamicLightningGap;
			bckLightningTimer = -Nebula.BackgroundLightningGap;
        }

        public void ResetInteriorPuffs()
        {
            Interior = new();
            foreach (var cld in Nebula.InteriorClouds)
            {
                Interior.Add(new CloudRenderer(this, cld, sprites, rand));
            }
        }

		public bool FogTransitioned()
		{
			return FogTransitionOpacity() >= 1f;
		}

        public float FogTransitionOpacity()
        {
            if (Math.Abs(Nebula.Zone!.EdgeFraction) < 0.000000001) // Instant transition
                return 1f;
            return CalculateTransition(Nebula.Zone);
        }

        float GetZoneEntryPercent(Zone zone) => MathHelper.Clamp(1 - zone.ScaledDistance(sysr.Camera.Position), 0, 1);

        private float CalculateTransition(Zone zone)
		{
			// Find transitional value based on how far into the zone we are
			// ScaledDistance is from 0 at center to 1 at edge. Reverse this.
			var sd = 1 - MathHelper.Clamp(zone.ScaledDistance(sysr.Camera.Position), 0f, 1f);
			return MathHelper.Clamp(sd / zone.EdgeFraction, 0, 1);
		}

		public void RenderFogTransition(RenderContext ren)
		{
			var c = GetFogColor();
			c.A = FogTransitionOpacity();
            ren.TintViewport(c);
        }

        private Color4 GetFogColor()
        {
            var color = Nebula.FogColor.Rgb;
            if (bckLightningActive)
                color += Nebula.BackgroundLightningColor.Rgb * RenderNoise.SampleLightning((int)(noiseFrame >> 1));
            return new Color4(color, 1.0f);
        }

		public void Update(double elapsed, double totalTime)
        {
            noiseFrame = (uint)((long)(totalTime * 60.0) + seed);
            var pos = sysr.Camera.Position;
            if (!Nebula.Zone!.ContainsPoint(pos))
            {
                return;
            }

            UpdateBackgroundLightning(elapsed);
            UpdateDynamicLightning(elapsed);
            var ep = GetZoneEntryPercent(Nebula.Zone);

            for (int i = 0; i < Interior.Count; i++)
            {
                Interior[i].Update(elapsed, sysr.Camera, ep, noiseFrame, rand);
            }
        }

        private double bckLightningTimer = 0.0;
        private bool bckLightningActive = false;

        private void UpdateBackgroundLightning(double elapsed)
		{
            // Vanilla St03 has lightning but with 0 duration
			if (!Nebula.BackgroundLightning || Nebula.BackgroundLightningDuration == 0)
				return;
            bckLightningActive = VariedTimer.Timestep(ref bckLightningTimer, elapsed, Nebula.BackgroundLightningDuration,
                Nebula.BackgroundLightningGap, rand);
		}

        private void UpdateDynamicLightning(double elapsed)
		{
			if (!Nebula.DynamicLightning)
				return;
            var newActive = VariedTimer.Timestep(ref dynLightningTimer, elapsed, Nebula.DynamicLightningDuration,
                Nebula.DynamicLightningGap, rand);
            if (dynLightningActive == false && newActive)
            {
                dynamicLightningDirection = rand.NextUnitVector();
            }
            dynLightningActive = newActive;
        }

		public void GetLighting(out bool FogEnabled, out Color4? Ambient, out Vector2 FogRange, out Color4 FogColor, out DirectionalLight? lightning)
		{
			Ambient = Nebula.AmbientColor;
			FogEnabled = Nebula.FogEnabled;
			FogColor = GetFogColor();
			FogRange = Nebula.FogRange;
			var ex = GetExclusion(sysr.Camera.Position);
			if (ex != null)
			{
				var factor = CalculateTransition(ex.Zone!);
				FogRange.Y = MathHelper.Lerp(FogRange.Y, ex.FogFar, factor);
			}
			if (dynLightningActive)
			{
                lightning = new(dynamicLightningDirection,
                    new Color3f(Nebula.DynamicLightningColor.R,
                    Nebula.DynamicLightningColor.G,
                    Nebula.DynamicLightningColor.B) * RenderNoise.SampleLightning((int)noiseFrame));
			}
            else
            {
                lightning = null;
            }
		}

        public bool InExclusionZone(Vector3 position) =>
            GetExclusion(position) != null;

        private NebulaExclusionZone? GetExclusion(Vector3 position)
		{
            return Nebula.ExclusionZones?.FirstOrDefault(zone => zone.Zone!.ContainsPoint(position));
        }

		public void Draw(CommandBuffer buffer)
		{
			var inside = Nebula.Zone!.ContainsPoint(sysr.Camera.Position);
            var z = RenderHelpers.GetZ(Matrix4x4.Identity, sysr.Camera.Position, Nebula.Zone.Position);
			if (!inside || !FogTransitioned())
				RenderFill(buffer, inside, z);
			DrawPuffRing(inside, buffer, z);
			if (inside)
			{
				var ex = GetExclusion(sysr.Camera.Position);
				if (ex != null)
					RenderExclusionZone(buffer, ex);
                var ep = GetZoneEntryPercent(Nebula.Zone);
                for (int i = 0; i < Interior.Count; i++)
                {
                    Interior[i].Draw(sysr.Billboards, sysr.ResourceManager,
                        ep, noiseFrame);
                }
			}
		}

        private Dictionary<string, RigidModel> shellModels = new();

        private void RenderExclusionZone(CommandBuffer buffer, NebulaExclusionZone ex)
		{
			if (ex.Shell == null)
				return;
            if (!shellModels.TryGetValue(ex.Shell.ModelFile!, out var shellModel))
            {
                var file = (IRigidModelFile) (ex.Shell.LoadFile(sysr.ResourceManager)!.Drawable);
                shellModel = file.CreateRigidModel(true, sysr.ResourceManager);
                shellModels[ex.Shell.ModelFile!] = shellModel;
            }

			Vector3 sz = Vector3.Zero;
			// Only render ellipsoid and sphere exteriors
			if (Nebula.Zone!.Shape == ShapeKind.Sphere)
				sz = Nebula.Zone.Size / 2; // we want radius instead of diameter
			else if (Nebula.Zone.Shape == ShapeKind.Ellipsoid)
				sz = new Vector3(Nebula.Zone.Size.X);
			else
				return;
			sz *= (1 / shellModel.GetRadius());
			var world = Matrix4x4.CreateScale(ex.ShellScalar * sz) * ex.Zone!.RotationMatrix * Matrix4x4.CreateTranslation(ex.Zone.Position);
			// var shell = (ModelFile)ex.Shell;
			// Calculate Alpha
			var alpha = ex.ShellMaxAlpha * CalculateTransition(ex.Zone);
			// Set all render materials. We don't want LOD for this Mesh.
            foreach (var pt in shellModel.AllParts)
            {
                foreach (var dc in pt.Mesh?.Levels?[0]?.Drawcalls ?? [])
                {
                    var mat = dc.GetMaterial(sysr.ResourceManager)?.Render;

                    if (mat is not BasicMaterial basic)
                    {
                        continue;
                    }

                    basic.Oc = alpha;
                    basic.OcEnabled = true;
                    basic.AlphaEnabled = true;
                    basic.Dc = new Color4(ex.ShellTint, alpha) * (Nebula.AmbientColor ?? Color4.White);
                }
            }

            shellModel.Update(0.0);
            shellModel.DrawBuffer(0, buffer, sysr.ResourceManager, world, ref LightingInstance.Empty);
        }

        private void AddPuffQuad(List<VertexBillboardColor2> vx, Vector3 pos, Vector2 size, Color4 c1, Color4 c2, float angle,
            Vector2 tl,Vector2 tr, Vector2 bl, Vector2 br)
        {
            vx.Add(new VertexBillboardColor2(
                pos, -0.5f * size.X, -0.5f * size.Y, angle,
                c1, c2,
                tl
            ));
            vx.Add(new VertexBillboardColor2(
                pos, 0.5f * size.X, -0.5f * size.Y, angle,
                c1, c2,
                tr
            ));
            vx.Add(new VertexBillboardColor2(
                pos, -0.5f * size.X, 0.5f * size.Y, angle,
                c1, c2,
                bl
            ));
            vx.Add(new VertexBillboardColor2(
                pos, 0.5f * size.X, 0.5f * size.Y, angle,
                c1, c2,
                br
            ));
        }

        private unsafe void DrawPuffRing(bool inside, CommandBuffer buffer, float z)
		{
            /* Skip rendering puff rings */
            if(!inside) {
                Vector3 sz;
                if (Nebula.Zone!.Shape == ShapeKind.Ellipsoid)
                    sz = Nebula.Zone.Size / 2; // we want radius instead of diameter
                else if (Nebula.Zone.Shape == ShapeKind.Sphere)
                    sz = new Vector3(Nebula.Zone.Size.X);
                else
                    return;
                var bitRadius = Nebula.ExteriorBitRadius * (1 + Nebula.ExteriorBitRandomVariation);
                var szR = Math.Max(sz.X, Math.Max(sz.Y, sz.Z));
                var sph = new BoundingSphere(Nebula.Zone.Position, (szR + bitRadius) * 1.2f);
                if (!sysr.Camera.FrustumCheck(sph))
                    return;
            }

            if (puffsIdx == -1)
                return;
            var world = Nebula.Zone!.RotationMatrix * Matrix4x4.CreateTranslation(Nebula.Zone.Position);
            var wh = buffer.WorldBuffer.SubmitMatrix(ref world);
            /* Actually Render */
			var sd = 1 - MathHelper.Clamp(Nebula.Zone.ScaledDistance(sysr.Camera.Position), 0f, 1f);
			var factor = MathHelper.Clamp(sd / Nebula.Zone.EdgeFraction, 0, 1);
            var idx = puffsIdx;
            for (var i = 0; i < Exterior.Count; i++)
			{
				var p = Exterior[i];
                buffer.AddCommand(p.Material, null, wh, ref LightingInstance.Empty
                    , sysr.QuadBuffer.VertexBuffer, 1.0f,
                    PrimitiveTypes.TriangleList, 0, idx, 2, inside ? SortLayers.NEBULA_INSIDE : SortLayers.NEBULA_NORMAL,
                    z, null, i, *(int*)&factor);
                idx += 6;
			}
		}

        private void GenerateExteriorPuffs()
        {
            var rn = new Random((int)seed);
            var verts = new List<VertexBillboardColor2>();
            GeneratePuffRing(0.25f, rn, verts);
            GeneratePuffRing(0.5f, rn, verts);
			GeneratePuffRing(0.75f, rn, verts);
            puffVertices = verts.ToArray();
		}

        public void UploadPuffs() => puffsIdx =  sysr.QuadBuffer.DoVertices(puffVertices);

        private void GeneratePuffRing(float ypct, Random rn, List<VertexBillboardColor2> verts)
		{
			Vector3 sz;
            switch (Nebula.Zone?.Shape)
            {
                // Only render ellipsoid and sphere exteriors
                case ShapeKind.Ellipsoid:
                    sz = Nebula.Zone.Size / 2; // we want radius instead of diameter
                    break;
                case ShapeKind.Sphere:
                    sz = new Vector3(Nebula.Zone.Size.X);
                    break;
                default:
                    return;
            }

			var yval = ypct * sz.Y;
			var puffcount = rn.Next(Nebula.ExteriorMinBits, Nebula.ExteriorMaxBits + 1);
			double currentAngle = 0;
			var deltaAngle = (2 * Math.PI) / puffcount;
			for (var i = 0; i < puffcount; i++)
			{
				var y = rn.NextFloat(
					yval - (sz.Y * Nebula.ExteriorMoveBitPercent),
					yval + (sz.Y * Nebula.ExteriorMoveBitPercent)
				);
				var pos = PrimitiveMath.GetPointOnRadius(sz, y, (float)currentAngle);
				var puffPos = new Vector3(pos.X, pos.Y - (sz.Y / 2), pos.Z);
				var radius = rn.NextFloat(
					Nebula.ExteriorBitRadius * (1 - Nebula.ExteriorBitRandomVariation),
					Nebula.ExteriorBitRadius * (1 + Nebula.ExteriorBitRandomVariation)
				);
                var puffSize = new Vector2(radius * 2);
                var shape = sprites.GetShape(Nebula.ExteriorCloudShapes?.GetNext(rn));
                var angle = rn.NextFloat(-MathF.PI, MathF.PI);
                AddPuffQuad(verts, puffPos, puffSize, Nebula.ExteriorColor, Nebula.FogColor, angle,
                    new Vector2(shape.Dimensions.X, shape.Dimensions.Y),
                    new Vector2(shape.Dimensions.X + shape.Dimensions.Width, shape.Dimensions.Y),
                    new Vector2(shape.Dimensions.X, shape.Dimensions.Y + shape.Dimensions.Height),
                    new Vector2(shape.Dimensions.X + shape.Dimensions.Width, shape.Dimensions.Y + shape.Dimensions.Height)
                );

                Exterior.Add(new ExteriorPuff()
                    { Position = puffPos, Material = new NebulaPuffMaterial(sysr.ResourceManager, shape.Texture) });
				currentAngle += deltaAngle;
			}
		}

        private struct ExteriorPuff
        {
            public Vector3 Position;
            public NebulaPuffMaterial Material;
        }

        private NebulaInteriorMaterial? fillMaterial;

        private void RenderFill(CommandBuffer buffer, bool inside, float z)
		{
			if (Nebula.ExteriorFill == null) return;
			Vector3 sz = Vector3.Zero;
			// Only render ellipsoid and sphere exteriors
			if (Nebula.Zone!.Shape == ShapeKind.Ellipsoid)
				sz = Nebula.Zone.Size / 2; // we want radius instead of diameter
			else if (Nebula.Zone.Shape == ShapeKind.Sphere)
				sz =  new Vector3(Nebula.Zone.Size.X);
			else
				return;
			var p = Nebula.Zone.Position;
            var sph = new BoundingSphere(p, Math.Max(sz.X, Math.Max(sz.Y, sz.Z)) * 1.2f);
            if (!sysr.Camera.FrustumCheck(sph))
                return;

            fillMaterial ??= new NebulaInteriorMaterial(sysr.ResourceManager, Nebula.ExteriorFill, Nebula.FogColor);
            var transform = Matrix4x4.CreateScale(sz) * Nebula.Zone.RotationMatrix * Matrix4x4.CreateTranslation(p);
            var world = buffer.WorldBuffer.SubmitMatrix(ref transform);

            buffer.AddCommand(
                fillMaterial,
                null,
                world,
                ref LightingInstance.Empty,
                sysr.QuadBuffer.VertexBuffer,
                1.0f,
                PrimitiveTypes.TriangleList,
                0,
                0,
                QuadBuffer.NebulaFillPrimCount,
                inside ? SortLayers.NEBULA_INSIDE : SortLayers.NEBULA_NORMAL,
                z, null,
                Exterior?.Count ?? 0
            );
        }
	}
}
