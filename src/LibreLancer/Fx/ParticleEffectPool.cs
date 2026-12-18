// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Numerics;
using System.Runtime.InteropServices;
using LibreLancer.Graphics;
using LibreLancer.Graphics.Vertices;
using LibreLancer.Render;
using LibreLancer.Render.Materials;
using LibreLancer.Resources;

namespace LibreLancer.Fx
{
    public unsafe class ParticleEffectPool : IDisposable
    {
        // Limits
        private const int PARTICLE_SIZE = 16 * sizeof(float);

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        struct ParticleBase(Vector2 corner) : IVertexType
        {
            public Vector2 Corner = corner;
            public VertexDeclaration GetVertexDeclaration() => new(
                2 * sizeof(float),
                new VertexElement(0, VertexElementType.Float2, 0));
        }


        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        struct ParticleInstance : IVertexType
        {
            public Vector3 Position;
            public Vector3 Normal;
            public float Rotate;
            public Vector4 TextureCoordinates;
            public Vector2 HalfSize;
            public VertexDiffuse Color;

            public VertexDeclaration GetVertexDeclaration() => new(
                14 * sizeof(float),
                new VertexElement(1, VertexElementType.Float3, 0),
                new VertexElement(2, VertexElementType.Float3, 3 * sizeof(float)),
                new VertexElement(3, VertexElementType.Float, 6 * sizeof(float)),
                new VertexElement(4, VertexElementType.Float4, 7 * sizeof(float)),
                new VertexElement(5, VertexElementType.Float2, 11 * sizeof(float)),
                new VertexElement(6, VertexElementType.Byte4Norm, 13 * sizeof(float))
            );
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, Size = PARTICLE_SIZE)]
        struct BeamData
        {
            public Vector3 Position;
            private float padding;
            public Vector3 Normal;
            public float HalfSize;
            public Vector4 TextureCoordinates;
            public Color4 Color;
        }

        public const int MaxParticles = 30_000;

        private StorageBuffer beamSbo;

        private VertexBuffer particleVbo;
        private ElementBuffer particleEbo;
        private InstanceBuffer particleIbo;
        private ParticleInstance* instancePtr;

        private CommandBuffer cmd;
        private RenderContext ctx;

        private ParticleMaterial particleMaterial;
        private ParticleBeamMaterial beamMaterial;

        private ICamera camera = null!;
        public ICamera Camera => camera;
        public LineRenderer? Debug;
        public bool DrawDebug;

        public ParticleEffectPool(RenderContext context, CommandBuffer commands)
        {
            cmd = commands;
            ctx = context;
            // Set up vertices
            // StorageBuffer takes (element count, stride): MaxParticles elements of PARTICLE_SIZE
            // bytes (previously this multiplied by PARTICLE_SIZE twice, allocating a 122 MiB UBO
            // per renderer and causing memory pressure / jetsam kills with multiple pools).
            beamSbo = new StorageBuffer(context, MaxParticles, PARTICLE_SIZE);
            beamMaterial = new(beamSbo);

            particleVbo = new VertexBuffer(context, typeof(ParticleBase), 4);
            particleVbo.SetData<ParticleBase>([
                new(new(-1, -1)),
                new(new(1, -1)),
                new(new(-1, 1)),
                new(new(1, 1))
            ], SetOption.Keep);
            particleEbo = new ElementBuffer(context, 6);
            particleEbo.SetData([0,1,2,1,3,2], SetOption.Keep);
            particleVbo.SetElementBuffer(particleEbo);
            particleIbo = new InstanceBuffer(context, particleVbo, new ParticleInstance(), MaxParticles);
            particleMaterial = new();

        }

        public void StartFrame(ICamera camera)
        {
            this.camera = camera;
            beamSbo.BeginStreaming();
            instancePtr = (ParticleInstance*)particleIbo.BeginStreaming();
            particleMaterial.Parameters.Clear();
            beamMaterial.Parameters.Clear();
            lastBeam = beamPtr = 0;
            lastParticle = nextParticle = 0;
        }

        private int lastBeam = 0;
        private int beamPtr = 0;
        private int lastParticle = 0;
        private int nextParticle = 0;

        public void AddParticle(
            ParticleTexture texture,
            Vector3 pos,
            Vector2 size,
            Color4 color,
            float frame,
            Vector3 normal,
            float angle,
            bool flipU,
            bool flipV)
        {
            if (color.A <= 0.0001f) //won't render
                return;
            if (nextParticle == MaxParticles)
                return;
            var frameNo = (int) Math.Floor((texture.FrameCount - 1) * frame);
            var texCoords = texture.GetCoordinates(frameNo);
            float top = flipV ? texCoords.Y + texCoords.W : texCoords.Y;
            float bottom = flipV ? texCoords.Y : texCoords.Y + texCoords.W;
            float left = flipU ? texCoords.X + texCoords.Z : texCoords.X;
            float right = flipU ? texCoords.X : texCoords.X + texCoords.Z;
            instancePtr[nextParticle++] = new()
            {
                Position = pos,
                Color = (VertexDiffuse)color,
                Normal = normal,
                Rotate = angle,
                TextureCoordinates = new(left,top,right,bottom),
                HalfSize = size * 0.5f,
            };
        }

        public void AddBeamPoint(
            Vector3 position,
            Vector3 forward,
            float halfSize,
            Vector4 textureCoordinates,
            Color4 color
        )
        {
            beamSbo.Data<BeamData>(beamPtr) = new()
            {
                Position = position,
                Normal = forward,
                HalfSize = halfSize,
                TextureCoordinates = textureCoordinates,
                Color = color
            };
            beamPtr += beamSbo.Stride;
        }

        public void DrawBeamBuffer(Texture texture, ushort blendInfo, float z)
        {
            int offset = lastBeam;
            int length = beamPtr - lastBeam;
            int count = length / beamSbo.Stride;

            if (count > 256)
            {
                throw new InvalidOperationException("256-limit for FLBeamAppearance exceeded (should never happen)");
            }

            var triCount = (count - 1) * 2;
            if (triCount == 0)
            {
                if (beamPtr != MaxParticles)
                {
                    beamPtr = beamSbo.GetAlignedOffset(beamPtr);
                }
                lastBeam = beamPtr;
                return;
            }
            // Section one
            cmd.AddCommand(
                beamMaterial, null,
                cmd.WorldBuffer.Identity, ref LightingInstance.Empty,
                null, 1.0f, PrimitiveTypes.TriangleStrip, -1, 0, triCount,
                SortLayers.OBJECT, z, null, 0,
                beamMaterial.AddParameters(texture, blendInfo, false, offset, length)
            );
            // Rotated section
            cmd.AddCommand(
                beamMaterial, null,
                cmd.WorldBuffer.Identity, ref LightingInstance.Empty,
                null, 1.0f, PrimitiveTypes.TriangleStrip, -1, 0, triCount,
                SortLayers.OBJECT, z, null, 1,
                beamMaterial.AddParameters(texture, blendInfo, true, offset, length)
            );
            if (beamPtr != MaxParticles)
            {
                beamPtr = beamSbo.GetAlignedOffset(beamPtr);
            }
            lastBeam = beamPtr;
        }


        public void DrawBuffer(ParticleDrawKind drawKind, FxBasicAppearance app, ResourceManager res, Matrix4x4 tr, int drawIndex)
        {
            if (lastParticle == nextParticle)
                return;
            var z = RenderHelpers.GetZ(camera.Position, Vector3.Transform(Vector3.Zero, tr));
            var texture = app.TextureHandler.Texture ?? res.WhiteTexture;
            if (texture == null) throw new InvalidOperationException("texture null");
            int start = lastParticle;
            int count = nextParticle - lastParticle;
            cmd.AddTransparentCommandInstanced(
                particleMaterial, cmd.WorldBuffer.Identity,
                particleIbo, PrimitiveTypes.TriangleList, 0, 2,
                start, count, SortLayers.OBJECT, z, drawIndex,
                particleMaterial.AddParameters(texture, app.BlendInfo, drawKind)
                );
            lastParticle = nextParticle;
        }

        public void EndFrame()
        {
            beamSbo.EndStreaming(lastBeam);
            particleIbo.EndStreaming(lastParticle);
        }

        public void Dispose()
        {
            beamSbo.Dispose();
            particleIbo.Dispose();
            particleEbo.Dispose();
            particleVbo.Dispose();
        }
    }
}
