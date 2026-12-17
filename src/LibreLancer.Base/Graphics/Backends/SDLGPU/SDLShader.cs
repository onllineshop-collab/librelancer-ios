using System;
using System.Threading;

namespace LibreLancer.Graphics.Backends.SDLGPU;

class SDLShader : IShader
{
    private static uint nextId = 1;
    public uint ID { get; }
    public IntPtr VertexShader;
    public IntPtr FragmentShader;
    public uint InputMask;

    record struct MergedUniform(uint Binding, uint SizeInBytes, int Vertex, int Fragment);

    private UniformBlockStore blocks;

    private uint[] vtxBuffers;
    private uint[] fragBuffers;

    private uint fragStorageOffsets;
    private bool fragCameraBuffer;
    private uint vertStorageOffsets;
    private bool vertCameraBuffer;
    private int vertexTextures;
    private int fragmentTextures;

    public ShaderHash Hash;


    public unsafe SDLShader(SDLRenderContext context, ReadOnlySpan<byte> program)
    {
        ID = Interlocked.Increment(ref nextId);

        MergedUniform[] vtxUniforms;
        MergedUniform[] fragUniforms;

        var reader = new SpanReader(ShaderBytecodes.GetBytecode(program, context.BytecodeFormat));
        Hash = new ShaderHash()
        {
            A = reader.ReadUInt64(),
            B = reader.ReadUInt64(),
            C = reader.ReadUInt64(),
            D = reader.ReadUInt64()
        };
        InputMask = reader.ReadVarUInt32();
        var vtxCreate = new SDL3.SDL_GPUShaderCreateInfo();
        vtxCreate.stage = SDL3.SDL_GPUShaderStage.SDL_GPU_SHADERSTAGE_VERTEX;
        vtxCreate.format = context.BytecodeFormat;
        vtxCreate.num_samplers = reader.ReadVarUInt32();
        vertexTextures = (int)vtxCreate.num_samplers;
        vtxCreate.num_storage_textures = reader.ReadVarUInt32();
        vtxCreate.num_storage_buffers = reader.ReadVarUInt32();
        vtxBuffers = new uint[vtxCreate.num_storage_buffers];
        for (int i = 0; i < vtxBuffers.Length; i++)
        {
            vtxBuffers[i] = reader.ReadVarUInt32();
        }
        vertCameraBuffer = reader.ReadByte() != 0;
        vtxCreate.num_uniform_buffers = reader.ReadVarUInt32();
        vtxUniforms = new MergedUniform[vtxCreate.num_uniform_buffers];
        for (uint i = 0; i < vtxCreate.num_uniform_buffers; i++)
        {
            vtxUniforms[i] = new(reader.ReadVarUInt32(), reader.ReadVarUInt32(), (int)i, -1);
        }
        if (vtxCreate.num_storage_buffers > (vertCameraBuffer ? 1 : 0))
        {
            vertStorageOffsets = vtxCreate.num_uniform_buffers;
            vtxCreate.num_uniform_buffers++;
        }
        var vtxEntry = reader.ReadSpanUTF8();
        var vtxCode = reader.ReadBytes((int)reader.ReadVarUInt32());
        var fragCreate = new SDL3.SDL_GPUShaderCreateInfo();
        fragCreate.stage = SDL3.SDL_GPUShaderStage.SDL_GPU_SHADERSTAGE_FRAGMENT;
        fragCreate.format = context.BytecodeFormat;
        fragCreate.num_samplers = reader.ReadVarUInt32();
        fragmentTextures = (int)fragCreate.num_samplers;
        fragCreate.num_storage_textures = reader.ReadVarUInt32();
        fragCreate.num_storage_buffers = reader.ReadVarUInt32();
        fragBuffers = new uint[fragCreate.num_storage_buffers];
        for (int i = 0; i < fragBuffers.Length; i++)
        {
            fragBuffers[i] = reader.ReadVarUInt32();
        }
        fragCameraBuffer = reader.ReadByte() != 0;
        fragCreate.num_uniform_buffers = reader.ReadVarUInt32();
        fragUniforms = new MergedUniform[fragCreate.num_uniform_buffers];
        for (uint i = 0; i < fragCreate.num_uniform_buffers; i++)
        {
            fragUniforms[i] = new(reader.ReadVarUInt32(), reader.ReadVarUInt32(), -1, (int)i);
        }
        if (fragCreate.num_storage_buffers > (fragCameraBuffer ? 1 : 0))
        {
            fragStorageOffsets = fragCreate.num_uniform_buffers;
            fragCreate.num_uniform_buffers++;
        }
        if ((vtxUniforms.Length + fragUniforms.Length) > 31)
        {
            throw new InvalidOperationException("Too many uniform blocks");
        }
        var fragEntry = reader.ReadSpanUTF8();
        var fragCode = reader.ReadBytes((int)reader.ReadVarUInt32());
        fixed (byte* vtxPtr = vtxCode, fragPtr = fragCode,
               vtxEntryPtr = vtxEntry, fragEntryPtr = fragEntry)
        {
            vtxCreate.entrypoint = vtxEntryPtr;
            vtxCreate.code = vtxPtr;
            vtxCreate.code_size = (nuint)vtxCode.Length;
            fragCreate.entrypoint = fragEntryPtr;
            fragCreate.code = fragPtr;
            fragCreate.code_size = (nuint)fragCode.Length;
            VertexShader = SDL3.SDL_CreateGPUShader(context.Device, vtxCreate);
            if (VertexShader == IntPtr.Zero)
            {
                throw SDLRenderContext.CreateException("Failed to create vertex shader");
            }
            FragmentShader = SDL3.SDL_CreateGPUShader(context.Device, fragCreate);
            if (FragmentShader == IntPtr.Zero)
            {
                throw SDLRenderContext.CreateException("Failed to create fragment shader");
            }
        }

        Span<MergedUniform> mergeBuffer = stackalloc MergedUniform[32];
        vtxUniforms.CopyTo(mergeBuffer);
        int uniformCount = vtxUniforms.Length;
        foreach (var fb in fragUniforms)
        {
            bool found = false;
            for (int i = 0; i < vtxUniforms.Length; i++)
            {
                if (mergeBuffer[i].Binding == fb.Binding)
                {
                    mergeBuffer[i] = fb with
                    {
                        Vertex = mergeBuffer[i].Vertex,
                        SizeInBytes = Math.Max(fb.SizeInBytes, mergeBuffer[i].SizeInBytes)
                    };
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                mergeBuffer[uniformCount++] = fb;
            }
        }
        Span<MergedUniform> uniforms = mergeBuffer.Slice(0, uniformCount);
        int maxUniformBinding = 0;
        int blocksSet = 0;
        for (int i = 0; i < uniforms.Length; i++)
        {
            blocksSet |= (int)(1 << (int)uniforms[i].Binding);
            maxUniformBinding = Math.Max((int)(uniforms[i].Binding + 1), maxUniformBinding);
        }
        blocks = new(maxUniformBinding);
        blocks.BlocksSet = blocksSet;
        for (int i = 0; i < uniforms.Length; i++)
        {
            var u = uniforms[i];
            ref var b = ref blocks.Blocks[u.Binding];
            b.VertexBinding = u.Vertex;
            b.FragmentBinding = u.Fragment;
            b.SizeInBytes = (int)u.SizeInBytes;
        }
        blocks.CreateStorage();
    }

    public void BindTextures(
        SDLRenderContext ctx,
        IntPtr renderPass,
        ref RenderPassData passData)
    {
        Span<SDL3.SDL_GPUTextureSamplerBinding> bindings = stackalloc SDL3.SDL_GPUTextureSamplerBinding[8];
        if (fragmentTextures > 0)
        {
            var fragBindings = bindings.Slice(0, fragmentTextures);
            for (int i = 0; i < fragmentTextures; i++)
            {
                fragBindings[i] = new SDL3.SDL_GPUTextureSamplerBinding()
                {
                    texture = ctx.FragmentTextures[i].Texture,
                    sampler = ctx.GetSampler(ctx.FragmentSamplers[i])
                };
            }

            if (RenderPassData.SamplersNeedUpdate(RenderPassData.GetCurrentFragmentSamplers(ref passData), fragBindings))
            {
                passData.SetCurrentFragmentSamplers(fragBindings);
                SDL3.SDL_BindGPUFragmentSamplers(renderPass, 0, fragBindings, (uint)fragmentTextures);
            }
        }
        if (vertexTextures > 0)
        {
            var vertBindings = bindings.Slice(0, vertexTextures);
            for (int i = 0; i < vertexTextures; i++)
            {
                vertBindings[i] = new SDL3.SDL_GPUTextureSamplerBinding()
                {
                    texture = ctx.VertexTextures[i].Texture,
                    sampler = ctx.GetSampler(ctx.VertexSamplers[i])
                };
            }

            if (RenderPassData.SamplersNeedUpdate(RenderPassData.GetCurrentVertexSamplers(ref passData),
                    vertBindings))
            {
                passData.SetCurrentFragmentSamplers(vertBindings);
                SDL3.SDL_BindGPUVertexSamplers(renderPass, 0, vertBindings, (uint)vertexTextures);
            }
        }
    }

    public unsafe void BindStorageBuffers(
        SDLRenderContext ctx,
        IntPtr renderPass,
        IntPtr commandBuffer,
        ref RenderPassData data)
    {
        Span<IntPtr> buffers = stackalloc IntPtr[8];
        int* offsets = stackalloc int[8];
        if (vtxBuffers.Length > 0)
        {
            var vtxBindings = buffers.Slice(0, vtxBuffers.Length);
            for (int i = 0; i < vtxBuffers.Length; i++)
            {
                var b = vtxBuffers[i];
                if (!ctx.StorageBindings.TryGetValue((int)b, out var bstr) ||
                    bstr.Buffer.IsDisposed)
                {
                    throw new Exception($"Binding {b} requires bound StorageBuffer");
                }
                buffers[i] = bstr.Buffer.Buffer;
                offsets[i] = bstr.Offset;
            }
            if (RenderPassData.StorageNeedUpdate(RenderPassData.GetCurrentVertexStorage(ref data), vtxBindings))
            {
                data.SetCurrentVertexStorage(vtxBindings);
                SDL3.SDL_BindGPUVertexStorageBuffers(renderPass, 0, buffers, (uint)vtxBuffers.Length);
            }
            int start = vertCameraBuffer ? 1 : 0;
            int len = vtxBuffers.Length - start;
            if (len > 0)
            {
                SDL3.SDL_PushGPUVertexUniformData(commandBuffer, vertStorageOffsets, (IntPtr)(&offsets[start]),
                    (uint)(4 * len));
                data.VertexSlots[(int)vertStorageOffsets] = default;
            }
        }
        if (fragBuffers.Length > 0)
        {
            var fragBinding = buffers.Slice(0, fragBuffers.Length);

            for (int i = 0; i < fragBuffers.Length; i++)
            {
                var b = fragBuffers[i];
                if (!ctx.StorageBindings.TryGetValue((int)b, out var bstr) ||
                    bstr.Buffer.IsDisposed)
                {
                    throw new Exception($"Binding {b} requires bound StorageBuffer");
                }
                buffers[i] = bstr.Buffer.Buffer;
                offsets[i] = bstr.Offset;
            }
            if (RenderPassData.StorageNeedUpdate(RenderPassData.GetCurrentFragmentStorage(ref data), fragBinding))
            {
                data.SetCurrentFragmentStorage(fragBinding);
                SDL3.SDL_BindGPUFragmentStorageBuffers(renderPass, 0, buffers, (uint)fragBuffers.Length);
            }
            int start = fragCameraBuffer ? 1 : 0;
            int len = fragBuffers.Length - start;
            if (len > 0)
            {
                SDL3.SDL_PushGPUFragmentUniformData(commandBuffer, fragStorageOffsets, (IntPtr)(&offsets[start]),
                    (uint)(4 * len));
                data.FragmentSlots[(int)fragStorageOffsets] = default;
            }
        }
    }

    public void PushUniforms(IntPtr commandBuffer, ref RenderPassData buf)
    {
        for (int i = 0; i < blocks.Blocks.Length; i++)
        {
            ref var b = ref blocks.Blocks[i];
            if (blocks.UpdateBlock(i, out _))
            {
                if (b.VertexBinding != -1)
                {
                    SDL3.SDL_PushGPUVertexUniformData(
                        commandBuffer, (uint)b.VertexBinding, b.BlockCurrent, (uint)b.SizeInBytes);
                    buf.VertexSlots[b.VertexBinding].Data = b.BlockCurrent;
                    buf.VertexSlots[b.VertexBinding].DataSize = b.SizeInBytes;
                }

                if (b.FragmentBinding != -1)
                {
                    SDL3.SDL_PushGPUFragmentUniformData(
                        commandBuffer, (uint)b.FragmentBinding, b.BlockCurrent, (uint)b.SizeInBytes);
                    buf.FragmentSlots[b.FragmentBinding].Data = b.BlockCurrent;
                    buf.FragmentSlots[b.FragmentBinding].DataSize = b.SizeInBytes;
                }
            }
            else if ((blocks.BlocksSet & (1 << i)) != 0)
            {
                if (b.VertexBinding != -1 &&
                    (buf.VertexSlots[b.VertexBinding].Data != b.BlockCurrent || buf.VertexSlots[b.VertexBinding].DataSize != b.SizeInBytes))
                {
                    SDL3.SDL_PushGPUVertexUniformData(
                        commandBuffer, (uint)b.VertexBinding, b.BlockCurrent, (uint)b.SizeInBytes);
                    buf.VertexSlots[b.VertexBinding].Data = b.BlockCurrent;
                    buf.VertexSlots[b.VertexBinding].DataSize = b.SizeInBytes;
                }

                if (b.FragmentBinding != -1 &&
                    (buf.FragmentSlots[b.FragmentBinding].Data != b.BlockCurrent || buf.FragmentSlots[b.FragmentBinding].DataSize != b.SizeInBytes))
                {
                    SDL3.SDL_PushGPUFragmentUniformData(
                        commandBuffer, (uint)b.FragmentBinding, b.BlockCurrent, (uint)b.SizeInBytes);
                    buf.FragmentSlots[b.FragmentBinding].Data = b.BlockCurrent;
                    buf.FragmentSlots[b.FragmentBinding].DataSize = b.SizeInBytes;
                }
            }
        }
    }

    public void SetUniformBlock<T>(int index, ref T data, bool forceUpdate)
        where T : unmanaged
        => blocks.SetUniformBlock(index, ref data, forceUpdate);

    public bool HasUniformBlock(int index) => blocks.HasUniformBlock(index);

    public ref ulong UniformBlockTag(int index) => ref blocks.UniformBlockTag(index);
}
