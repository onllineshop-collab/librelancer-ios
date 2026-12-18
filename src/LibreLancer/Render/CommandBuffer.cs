// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Numerics;
using LibreLancer.Graphics;
using LibreLancer.Graphics.Vertices;
using LibreLancer.Utf.Cmp;

namespace LibreLancer.Render
{
    public class CommandBuffer : IDisposable
    {
        private const int MAX_COMMANDS = 16384;
        private const int MAX_TRANSPARENT_COMMANDS = 16384;

        // public List<RenderCommand> Commands = new List<RenderCommand>();
        // RenderCommand[] Commands = new RenderCommand[MAX_COMMANDS];
        private RenderCommand[] Transparents = new RenderCommand[MAX_TRANSPARENT_COMMANDS];
        private BillboardCommand[] billboardCommands = new BillboardCommand[MAX_TRANSPARENT_COMMANDS];
        private ulong[] transparentKeys = new ulong [MAX_TRANSPARENT_COMMANDS];

        private int currentCommand = 0;
        private int transparentCommand = 0;
        private int billboardCommand = 0;
        private int sortCount = 0;
        private RenderContext rstate;
        public StorageBuffer BonesBuffer;
        public LightingBuffer LightsBuffer;
        public int BonesMax;
        public int BonesOffset;
        public WorldMatrixBuffer WorldBuffer;
        public ICamera? Camera;

        static ulong Float2Index(float f)
        {
            var i = BitConverter.SingleToInt32Bits(f);
            var mask = (uint)(-(i >> 31)) | 0x80000000;
            return (ulong)(i ^ mask);
        }

        static ulong MakeKey(uint sortlayer, float z, int drawIndex, uint cmdIndex,
            bool isBillboard) =>
            ((ulong)sortlayer << 62) |
            (Float2Index(-z) << 30) |
            ((ulong)MathHelper.Clamp(drawIndex, 0, 1023) << 20) |
            (isBillboard ? 0x80000UL : 0UL) |
            (cmdIndex & 0x7FFFF);

        static (int Index, bool IsBillboard) GetIndex(ulong key) =>
            ((int)(key & 0x7FFFF), (key & 0x80000UL) != 0);

        public CommandBuffer(RenderContext context)
        {
            rstate = context;
            // 16384 bone matrices (1 MiB) is far beyond any scene's skinned character count and
            // avoids a 4 MiB uniform buffer being mapped each frame on mobile.
            BonesBuffer = new StorageBuffer(context, 16384, 64);
            WorldBuffer = new WorldMatrixBuffer();
            LightsBuffer = new(context);
        }

        public void StartFrame(RenderContext rstate)
        {
            currentCommand = 0;
            transparentCommand = 0;
            sortCount = 0;
            billboardCommand = 0;
            WorldBuffer.Reset();
            this.rstate = rstate;
        }

        public void AddTransparentCommandInstanced(
            RenderMaterial material,
            WorldMatrixHandle world,
            InstanceBuffer buffer,
            PrimitiveTypes primitive,
            int start,
            int count,
            int startInstance,
            int instanceCount,
            uint layer,
            float z,
            int offset,
            int userData)
        {
            transparentKeys[sortCount++] = MakeKey(layer, z, offset, (uint)transparentCommand, false);
            Transparents[transparentCommand++] = new RenderCommand()
            {
                Material = material,
                MaterialAnim = null,
                Buffer = buffer,
                BaseVertex = startInstance,
                InstanceCount = instanceCount,
                Start = start,
                Count = count,
                Type = RenderCommand.MakeType(RenderCmdType.Material, primitive),
                World = world,
                UserData = userData,
                Opacity = 1,
                EnvMap = null
            };
        }

        public void AddCommand(
            RenderMaterial material,
            MaterialAnim? anim,
            WorldMatrixHandle world,
            ref LightingInstance lights,
            VertexBuffer? buffer,
            float opacity,
            PrimitiveTypes primitive,
            int baseVertex,
            int start,
            int count,
            uint layer,
            float z = 0,
            DfmSkinning? skinning = null,
            int offset = 0,
            int userData = 0,
            string? envMap = null)
        {
            if (count == 0)
            {
                throw new ArgumentException("count cannot be 0");
            }

            if (material.IsTransparent || opacity < 1)
            {
                transparentKeys[sortCount++] = MakeKey(layer, z, offset, (uint)transparentCommand, false);
                Transparents[transparentCommand++] = new RenderCommand()
                {
                    Material = material,
                    MaterialAnim = anim,
                    Lights = lights,
                    Buffer = buffer,
                    BaseVertex = baseVertex,
                    Start = start,
                    Count = count,
                    Type = RenderCommand.MakeType(RenderCmdType.Material, primitive),
                    World = world,
                    UserData = userData,
                    Opacity = opacity,
                    EnvMap = envMap
                };
            }
            else
            {
                if (skinning != null)
                {
                    material.Bones = BonesBuffer;
                    material.BufferOffset = skinning.BufferOffset;
                }
                else
                {
                    material.Bones = null;
                }
                LightsBuffer.Bind(ref lights);
                material.MaterialAnim = anim;
                material.World = world;
                long mut = FrameProfiler.BeginDetail();
                material.Use(rstate, buffer.VertexType, ref lights.Uniform, userData);
                FrameProfiler.MarkDetail(ProfSlot.MatUseCmd, ref mut);
                material.EnvMap = envMap;
                if (material.DoubleSided)
                {
                    rstate.Cull = false;
                }

                if (baseVertex == -1)
                    buffer.Draw(primitive, start, count);
                else
                    buffer.Draw(primitive, baseVertex, start, count);
                if (material.DoubleSided)
                {
                    rstate.Cull = true;
                }
            }
        }

        // TODO: Implement MaterialAnim for asteroids
        public void AddCommandFade(
            RenderMaterial material,
            WorldMatrixHandle world,
            ref LightingInstance lights,
            VertexBuffer? buffer,
            PrimitiveTypes primitive,
            int baseVertex,
            int start,
            int count,
            uint layer,
            Vector2 fadeParams,
            float z = 0,
            int offset = 0,
            int userData = 0)
        {
            transparentKeys[sortCount++] = MakeKey(layer, z, offset, (uint)transparentCommand, false);
            Transparents[transparentCommand++] = new RenderCommand()
            {
                Material = material,
                MaterialAnim = null,
                Lights = lights,
                Buffer = buffer,
                Start = start,
                Count = count,
                Type = RenderCommand.MakeType(RenderCmdType.MaterialFade, primitive),
                BaseVertex = baseVertex,
                FadeNear = fadeParams.X,
                FadeFar = fadeParams.Y,
                Opacity = 1,
                World = world,
                UserData = userData
            };
        }

        public void AddCommand(Billboards billboards, int hash, int index, uint sortLayer, float z)
        {
            transparentKeys[sortCount++] = MakeKey(sortLayer, z, 0, (uint)billboardCommand, true);
            billboardCommands[billboardCommand++] = new(billboards, hash, index);
        }

        public void DrawOpaque(RenderContext context)
        {
            SortTransparent();
            FillBillboards();
        }

        private void FillBillboards()
        {
            if (billboardCommand > 0)
            {
                billboardCommands[0].Source.FillIbo();
            }
        }

        private void SortTransparent()
        {
            Array.Sort(transparentKeys, 0, sortCount);
            for (var i = sortCount - 1; i >= 0; i--)
            {
                var (idx, billboard) = GetIndex(transparentKeys[i]);
                if (!billboard)
                    continue;
                var cmd = billboardCommands[idx];
                cmd.Source.AddIndices(cmd.Index);
            }
        }

        private int transparentCount = 0;

        public void DrawTransparent(RenderContext context)
        {
            Billboards? lastbb = null;
            for (var i = sortCount - 1; i >= 0; i--)
            {
                var (idx, billboard) = GetIndex(transparentKeys[i]);
                if (billboard)
                {
                    var cmd = billboardCommands[idx];
                    cmd.Source.Render(cmd.Index, cmd.Hash, context);
                    lastbb = cmd.Source;
                }
                else
                {
                    if (lastbb != null)
                    {
                        lastbb.FlushCommands(context);
                        lastbb = null;
                    }

                    Transparents[idx].Run(context, LightsBuffer);
                }
            }

            if (lastbb != null)
            {
                lastbb.FlushCommands(context);
            }
        }

        public void Dispose()
        {
            BonesBuffer.Dispose();
            WorldBuffer.Dispose();
        }
    }

    public enum RenderCmdType : byte
    {
        Material,
        MaterialFade
    }

    record struct BillboardCommand(Billboards Source, int Hash, int Index);

    public struct RenderCommand
    {
        public static byte MakeType(RenderCmdType cmdType, PrimitiveTypes prims = PrimitiveTypes.Points)
        {
            return (byte)(((byte)cmdType << 4) | (byte)prims);
        }

        public byte Type;
        public RenderMaterial Material;
        public WorldMatrixHandle World;
        public object? Buffer;
        public int BaseVertex;
        public int Start;
        public int Count;
        public int InstanceCount;
        public LightingInstance Lights;
        public MaterialAnim? MaterialAnim;
        public float FadeNear;
        public float FadeFar;
        public float Opacity;
        public int UserData;
        public string? EnvMap;

        public RenderCmdType CmdType => (RenderCmdType)(Type >> 4);
        public PrimitiveTypes Primitive => (PrimitiveTypes)(Type & 0xF);

        public void Run(RenderContext context, LightingBuffer lights)
        {
            Material.MaterialAnim = MaterialAnim;
            Material.World = World;
            Material.OpacityMultiplier = 1;
            Material.EnvMap = EnvMap;
            Material.Fade = CmdType == RenderCmdType.MaterialFade;
            Material.FadeNear = FadeNear;
            Material.FadeFar = FadeFar;
            Material.OpacityMultiplier = Opacity;
            lights.Bind(ref Lights);
            if (Material.DisableCull || Material.DoubleSided) context.Cull = false;
            if (Buffer is InstanceBuffer ib)
            {
                Material.Use(context, ib.Parent.VertexType, ref Lights.Uniform, UserData);
                ib.Draw(Primitive, Start, Count, BaseVertex, InstanceCount);
            }
            else if (Buffer is VertexBuffer vb)
            {
                Material.Use(context, vb.VertexType, ref Lights.Uniform, UserData);
                if (BaseVertex != -1)
                    vb.Draw(Primitive, BaseVertex, Start, Count);
                else
                    vb.Draw(Primitive, Start, Count);
            }
            else
            {
                Material.Use(context, new VertexPositionColorTexture(), ref Lights.Uniform, UserData);
                context.DrawNoVertexBuffer(Primitive, Count);
            }
            if (Material.DisableCull || Material.DoubleSided) context.Cull = true;
        }
    }
}
