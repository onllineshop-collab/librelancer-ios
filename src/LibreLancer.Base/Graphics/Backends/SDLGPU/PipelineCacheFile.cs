using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.Hashing;
using System.Runtime.InteropServices;

namespace LibreLancer.Graphics.Backends.SDLGPU;

unsafe class PipelineCacheFile
{
    private const uint Magic = 0xCAFE00AA;
    private const uint Version = 0;


    public List<VertexInputDescription> InputDescriptions = new();
    public List<ShaderHash> Shaders = new();
    public List<PipelineKey> Pipelines = new();

    public static bool TryRead(string filename, [NotNullWhen(true)]out PipelineCacheFile? cache)
    {
        cache = null;
        if (!File.Exists(filename))
            return false;
        List<VertexInputDescription> allDescriptions = new();
        List<ShaderHash> hashes = new();
        try
        {
            using var input = File.OpenRead(filename);
            using var container = new BinaryReader(input);

            if (input.Length < sizeof(uint) * 4)
                return false;

            uint magic = container.ReadUInt32();
            uint version = container.ReadUInt32();
            uint expectedCrc = container.ReadUInt32();
            uint payloadLength = container.ReadUInt32();

            if (magic != Magic || version != Version)
                return false;

            if (input.Length - input.Position < payloadLength)
                return false;

            byte[] payloadBuffer = new byte[payloadLength];
            container.ReadExactly(payloadBuffer);

            ReadOnlySpan<byte> payload = payloadBuffer;
            if (Crc32.HashToUInt32(payload) != expectedCrc)
                return false;

            using var ms = new MemoryStream(payloadBuffer, writable: false);
            using var reader = new BinaryReader(ms);
            int shaderCount = reader.ReadInt32();

            hashes = new(shaderCount);
            for (int i = 0; i < shaderCount; i++)
            {
                var sh = new ShaderHash
                {
                    A = reader.ReadUInt64(),
                    B = reader.ReadUInt64(),
                    C = reader.ReadUInt64(),
                    D = reader.ReadUInt64()
                };
                hashes.Add(sh);
            }

            int inputDescCount = reader.ReadInt32();
            allDescriptions = new List<VertexInputDescription>(inputDescCount);
            for (int i = 0; i < inputDescCount; i++)
            {
                var attributes = new SDL3.SDL_GPUVertexAttribute[reader.ReadInt32()];
                for (int j = 0; j < attributes.Length; j++)
                {
                    attributes[j] = new()
                    {
                        location = reader.ReadUInt32(),
                        buffer_slot = reader.ReadUInt32(),
                        format = (SDL3.SDL_GPUVertexElementFormat)reader.ReadUInt32(),
                        offset = reader.ReadUInt32()
                    };
                }
                var descriptions = new SDL3.SDL_GPUVertexBufferDescription[reader.ReadInt32()];
                for (int j = 0; j < descriptions.Length; j++)
                {
                    descriptions[j] = new()
                    {
                        slot = reader.ReadUInt32(),
                        pitch = reader.ReadUInt32(),
                        input_rate = (SDL3.SDL_GPUVertexInputRate)reader.ReadInt32(),
                        instance_step_rate = reader.ReadUInt32()
                    };
                }
                allDescriptions.Add(new(attributes, descriptions));
            }
            int pipelineCount = reader.ReadInt32();
            var pipelines = new List<PipelineKey>(pipelineCount);

            Span<PipelineKey> keySpan = stackalloc PipelineKey[1];
            Span<byte> keyBytes = MemoryMarshal.Cast<PipelineKey, byte>(keySpan);

            for (int i = 0; i < pipelineCount; i++)
            {
                reader.ReadExactly(keyBytes);
                pipelines.Add(keySpan[0]);
            }
            cache = new PipelineCacheFile()
            {
                InputDescriptions = allDescriptions,
                Pipelines = pipelines,
                Shaders = hashes
            };
            return true;

        }
        catch (Exception e)
        {
            FLLog.Warning("GPU", $"Pipeline cache error {e}");
            foreach (var d in allDescriptions)
                d.Dispose();
            return false;
        }
    }

    public void WriteCache(string filename)
    {
        try
        {
            using var ms = new MemoryStream();
            var bw = new BinaryWriter(ms);
            bw.Write(Shaders.Count);
            foreach (var sh in Shaders)
            {
                bw.Write(sh.A);
                bw.Write(sh.B);
                bw.Write(sh.C);
                bw.Write(sh.D);
            }
            bw.Write(InputDescriptions.Count);
            foreach(var d in InputDescriptions)
            {
                bw.Write(d.VertexInputState.num_vertex_attributes);
                for (int i = 0; i < d.VertexInputState.num_vertex_attributes; i++)
                {
                    var at = d.VertexInputState.vertex_attributes[i];
                    bw.Write(at.location);
                    bw.Write(at.buffer_slot);
                    bw.Write((uint)at.format);
                    bw.Write(at.offset);
                }
                bw.Write(d.VertexInputState.num_vertex_buffers);
                for(int i = 0; i < d.VertexInputState.num_vertex_buffers; i++)
                {
                    var buf = d.VertexInputState.vertex_buffer_descriptions[i];
                    bw.Write(buf.slot);
                    bw.Write(buf.pitch);
                    bw.Write((int)buf.input_rate);
                    bw.Write(buf.instance_step_rate);
                }
            }
            bw.Write(Pipelines.Count);
            Span<PipelineKey> key = stackalloc PipelineKey[1];
            Span<byte> keyBytes = MemoryMarshal.Cast<PipelineKey, byte>(key);
            foreach (var p in Pipelines)
            {
                key[0] = p;
                bw.Write(keyBytes);
            }
            bw.Flush();

            if (!ms.TryGetBuffer(out ArraySegment<byte> segment))
                throw new InvalidOperationException("MemoryStream buffer is not exposed.");

            if (ms.Length > uint.MaxValue)
                throw new InvalidOperationException("Cache payload exceeds uint max length.");

            ReadOnlySpan<byte> payload = segment.AsSpan(0, (int)ms.Length);
            uint crc32 = Crc32.HashToUInt32(payload);

            using var output = File.Create(filename);
            var container = new BinaryWriter(output);
            container.Write(Magic);
            container.Write(Version);
            container.Write(crc32);
            container.Write((uint)ms.Length);
            container.Write(payload);
        }
        catch (Exception e)
        {
            FLLog.Warning("Graphics", $"Pipeline cache write failed: {e}");
        }
    }
}
