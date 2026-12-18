// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using LibreLancer.Data.GameData;
using LibreLancer.Graphics;
using LibreLancer.Graphics.Vertices;
using LibreLancer.Resources;
using LibreLancer.Utf.Cmp;
using LibreLancer.Utf.Mat;

namespace LibreLancer.Render
{
    public abstract class RenderMaterial
    {
        private static int _key = 0;

        public int Key { get; private set; }

        protected RenderMaterial(ResourceManager? library)
        {
            Library = library;
            Key = Interlocked.Increment(ref _key);
        }

        public static bool VertexLighting = false;
        public MaterialAnim? MaterialAnim;
        public WorldMatrixHandle World = new();
        public ResourceManager? Library;
        public bool Fade = false;
        public float FadeNear = 0;
        public float FadeFar = 0;
        public float OpacityMultiplier = 1;
        public string? EnvMap;
        public StorageBuffer? Bones;
        public int BufferOffset;
        public abstract void Use(RenderContext rstate, IVertexType vertextype, ref ShaderLightingUniform lights, int userData);
        public abstract bool IsTransparent { get; }

        public virtual bool DisableCull
        {
            get { return false; }
        }

        public bool DoubleSided = false;
        private Texture?[] textures = new Texture?[8];
        private bool[] loaded = new bool[8];

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        private struct WorldBuffer
        {
            public Matrix4x4 WorldMatrix;
            public Matrix4x4 NormalMatrix;
        }

        protected unsafe void SetWorld(Shader shader, Matrix4x4 world, Matrix4x4 normal)
        {
            long pt = FrameProfiler.BeginDetail();
            shader.UniformBlockTag(0) = ulong.MaxValue;
            var b = new WorldBuffer() { WorldMatrix = world, NormalMatrix = normal };
            shader.SetUniformBlock(0, ref b);
            FrameProfiler.MarkDetail(ProfSlot.MatSetWorld, ref pt);
        }

        protected unsafe void SetWorld(Shader shader)
        {
            long pt = FrameProfiler.BeginDetail();
            if (World.Source == (Matrix4x4*) 0)
            {
                SetWorld(shader, Matrix4x4.Identity, Matrix4x4.Identity);
            }
            else if (shader.HasUniformBlock(0) &&
                     (World.ID == ulong.MaxValue || shader.UniformBlockTag(0) != World.ID))
            {
                shader.SetUniformBlock(0, ref Unsafe.AsRef<WorldBuffer>(World.Source), true);
                shader.UniformBlockTag(0) = World.ID;
            }
            FrameProfiler.MarkDetail(ProfSlot.MatSetWorld, ref pt);
        }

        public static unsafe void SetLights(Shader shader, ref ShaderLightingUniform lighting)
        {
            long pt = FrameProfiler.BeginDetail();
            shader.SetUniformBlock(2, ref lighting);
            FrameProfiler.MarkDetail(ProfSlot.MatSetLights, ref pt);
        }

        protected Texture? GetTexture(int cacheIndex, string? tex, bool bindNull = true)
        {
            if (tex == null || Library is null)
            {
                return bindNull ? Library?.FindTexture(ResourceManager.NullTextureName) : null;
            }

            textures[cacheIndex] ??= Library.FindTexture(tex);
            var texture = textures[cacheIndex];

            if (texture == null)
            {
                return texture;
            }

            if (texture.IsDisposed)
            {
                textures[cacheIndex] = Library.FindTexture(tex);
            }

            return textures[cacheIndex];
        }

        protected void SetTextureCoordinates(Shader shader, SamplerFlags t0, SamplerFlags t1 = 0, SamplerFlags t2 = 0,
            SamplerFlags t3 = 0)
        {
            Vector4i flags = new(
                (t0 & SamplerFlags.SecondUV) == SamplerFlags.SecondUV ? 1 : 0,
                (t1 & SamplerFlags.SecondUV) == SamplerFlags.SecondUV ? 1 : 0,
                (t2 & SamplerFlags.SecondUV) == SamplerFlags.SecondUV ? 1 : 0,
                (t3 & SamplerFlags.SecondUV) == SamplerFlags.SecondUV ? 1 : 0
            );

            if (shader.HasUniformBlock(5))
            {
                shader.SetUniformBlock(5, ref flags);
            }
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        private struct Flags2
        {
            public Vector4i A;
            public Vector4i B;
        }

        protected void SetTextureCoordinates(Shader shader, SamplerFlags t0, SamplerFlags t1, SamplerFlags t2,
            SamplerFlags t3, SamplerFlags t4, SamplerFlags t5 = 0)
        {
            var f2 = new Flags2
            {
                A = new(
                    (t0 & SamplerFlags.SecondUV) == SamplerFlags.SecondUV ? 1 : 0,
                    (t1 & SamplerFlags.SecondUV) == SamplerFlags.SecondUV ? 1 : 0,
                    (t2 & SamplerFlags.SecondUV) == SamplerFlags.SecondUV ? 1 : 0,
                    (t3 & SamplerFlags.SecondUV) == SamplerFlags.SecondUV ? 1 : 0
                ),
                B = new(
                    (t4 & SamplerFlags.SecondUV) == SamplerFlags.SecondUV ? 1 : 0,
                    (t5 & SamplerFlags.SecondUV) == SamplerFlags.SecondUV ? 1 : 0,
                    0, 0
                )
            };

            if (shader.HasUniformBlock(5))
            {
                shader.SetUniformBlock(5, ref f2);
            }
        }

        protected void BindTexture(RenderContext rstate, int cacheidx, string? tex, int unit, SamplerFlags flags,
            string? nullName = null)
        {
            long pt = FrameProfiler.BeginDetail();
            if (tex == null)
            {
                tex = nullName ?? ResourceManager.NullTextureName;
            }

            if (textures[cacheidx] == null || !loaded[cacheidx])
            {
                textures[cacheidx] = Library?.FindTexture(tex);
            }

            if (textures[cacheidx] == null)
            {
                textures[cacheidx] = Library?.FindTexture(ResourceManager.NullTextureName);
                loaded[cacheidx] = false;
            }
            else
            {
                loaded[cacheidx] = true;
            }

            var texture = textures[cacheidx];

            if (texture?.IsDisposed ?? true)
            {
                texture = textures[cacheidx] = (Texture2D?)Library?.FindTexture(tex);
            }

            if (texture == null)
            {
                texture = Library?.FindTexture(ResourceManager.NullTextureName);
            }

            var wrapS = WrapMode.Repeat;
            var wrapT = WrapMode.Repeat;
            if ((flags & SamplerFlags.ClampToEdgeU) == SamplerFlags.ClampToEdgeU)
            {
                wrapS = WrapMode.ClampToEdge;
            }
            if ((flags & SamplerFlags.ClampToEdgeV) == SamplerFlags.ClampToEdgeV)
            {
                wrapT = WrapMode.ClampToEdge;
            }
            if ((flags & SamplerFlags.MirrorRepeatU) == SamplerFlags.MirrorRepeatU)
            {
                wrapS = WrapMode.MirroredRepeat;
            }
            if ((flags & SamplerFlags.MirrorRepeatV) == SamplerFlags.MirrorRepeatV)
            {
                wrapT = WrapMode.MirroredRepeat;
            }
            if (!ReferenceEquals(rstate.Textures[unit], texture))
                rstate.Textures[unit] = texture;
            var sampler = new SamplerState(rstate.PreferredFilterLevel, wrapS, wrapT);
            if (!rstate.Samplers[unit].Equals(sampler))
                rstate.Samplers[unit] = sampler;
            FrameProfiler.MarkDetail(ProfSlot.MatBindTex, ref pt);
        }
    }
}
