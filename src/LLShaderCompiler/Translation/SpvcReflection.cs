using System.Runtime.InteropServices;
using LLShaderCompiler.SPIRVCross;

namespace LLShaderCompiler;

using static SpvcHelpers;

public static unsafe class SpvcReflection
{
    public const uint StorageOffsetBinding = 128;
    public const uint CameraBinding = 8;

    static void DescError(string file, spvc_compiler compiler, ShaderStage stage, uint id, uint expected, uint actual)
    {
        throw new ShaderCompilerException(ShaderError.InvalidDescriptorSet, file,0,0,
            $"Expected {stage.ToString().ToLower()} descriptor set {expected} for '{Spvc.compiler_get_name(compiler, id)}', got {actual}.");
    }

    public static string[] GetStorageBuffers(byte[] spirv)
    {
        using var ctx = ContextHandle.Create();
        LoadSPIRV(spirv, ctx, out var compiler, out var resources);
        nuint numStorageBuffers;
        spvc_reflected_resource* reflectedResources;

        RC(ctx, Spvc.resources_get_resource_list_for_type(resources, spvc_resource_type.StorageBuffer, &reflectedResources, &numStorageBuffers));

        List<(uint Binding, string Name)> storageDescriptors = new();
        for (nuint i = 0; i < numStorageBuffers; i++)
        {
            var binding = Spvc.compiler_get_decoration(compiler, reflectedResources[i].id, SpvDecoration.SpvDecorationBinding);
            var name = Spvc.compiler_get_name(compiler, reflectedResources[i].id);
            if(binding != CameraBinding)
                storageDescriptors.Add((binding, name));
        }

        return storageDescriptors.OrderBy(x => x.Binding)
            .Select(x => x.Name)
            .ToArray();
    }

    static void LoadSPIRV(byte[] spirv,
        ContextHandle ctx,
        out spvc_compiler compiler,
        out spvc_resources resources)
    {
        spvc_parsed_ir ir;
        fixed (byte* code = spirv)
        {
            RC(ctx, Spvc.context_parse_spirv(ctx, (uint*)code, (nuint)(spirv.Length / 4), &ir));
        }
        spvc_compiler c;
        spvc_resources r;
        RC(ctx, Spvc.context_create_compiler(ctx, spvc_backend.None, ir, spvc_capture_mode.TakeOwnership, &c));
        RC(ctx, Spvc.compiler_create_shader_resources(c, &r));
        RC(ctx,Spvc.compiler_build_combined_image_samplers(c));
        compiler = c;
        resources = r;
    }

    static void CheckImageSamplers(byte[] spirv, string file)
    {
        using var ctx = ContextHandle.Create();
        LoadSPIRV(spirv, ctx, out var compiler, out _);
        RC(ctx,Spvc.compiler_build_combined_image_samplers(compiler));

        spvc_combined_image_sampler* samplers;
        nuint numSamplers;

        RC(ctx,Spvc.compiler_get_combined_image_samplers(compiler, &samplers, &numSamplers));
        for (nuint i = 0; i < numSamplers; i++)
        {
            var tn = Spvc.compiler_get_name(compiler, samplers[i].image_id);
            var sn = Spvc.compiler_get_name(compiler, samplers[i].sampler_id);
            var textureBinding = Spvc.compiler_get_decoration(compiler, samplers[i].image_id, SpvDecoration.SpvDecorationBinding);
            var samplerBinding = Spvc.compiler_get_decoration(compiler, samplers[i].sampler_id, SpvDecoration.SpvDecorationBinding);
            if (textureBinding != samplerBinding)
            {
                throw new ShaderCompilerException(ShaderError.InvalidDescriptorSet, file, 0, 0,
                    $"Texture '{tn}' (index={textureBinding}) is sampled by mismatching sampler '{sn}' (index={samplerBinding})");
            }
        }
    }

    record struct Descriptor(uint Set, uint Binding);

    record struct UniformDescriptor(uint Set, uint Binding, uint SizeInBytes);

    class PossibleDescriptor
    {
        public uint? Set;
        public int SetPointer;
        public uint? Binding;
        public int BindingPointer;

        public bool TryGetDescriptor(out Descriptor desc)
        {
            if (Set != null && Binding != null)
            {
                desc = new(Set.Value, Binding.Value);
                return true;
            }
            desc = default;
            return false;
        }
    }
    private const ushort OpDecorate = 71;
    private const uint DecorationBinding = 33;
    private const uint DecorationDescriptorSet = 34;

    static byte[] RemapDescriptors(byte[] oldSpirv, Dictionary<Descriptor, Descriptor> mappings)
    {
        byte[] newSpirv = new byte[oldSpirv.Length];
        oldSpirv.CopyTo(newSpirv);
        var words = MemoryMarshal.Cast<byte, uint>(newSpirv.AsSpan());

        var targets = new Dictionary<uint, PossibleDescriptor>();

        int ip = 5;
        while (ip < words.Length)
        {
            uint instWord0 = words[ip];
            ushort wordCount = (ushort)(instWord0 >> 16);
            ushort opcode = (ushort)(instWord0 & 0xFFFF);
            if (opcode == OpDecorate && wordCount >= 4)
            {
                uint target = words[ip + 1];
                uint decoration = words[ip + 2];
                if (decoration == DecorationDescriptorSet)
                {
                    if (!targets.TryGetValue(target, out var d))
                    {
                        d = new();
                        targets[target] = d;
                    }
                    d.Set = words[ip + 3];
                    d.SetPointer = ip + 3;
                }
                else if (decoration == DecorationBinding)
                {
                    if (!targets.TryGetValue(target, out var d))
                    {
                        d = new();
                        targets[target] = d;
                    }
                    d.Binding = words[ip + 3];
                    d.BindingPointer = ip + 3;
                }
            }
            ip += wordCount;
        }

        foreach (var t in targets)
        {
            if (t.Value.TryGetDescriptor(out var desc) &&
                mappings.TryGetValue(desc, out var mapping))
            {
                words[t.Value.BindingPointer] = mapping.Binding;
                words[t.Value.SetPointer] = mapping.Set;
            }
        }

        return newSpirv;
    }

    public static ReflectedShader ReflectShader(byte[] spirv, ShaderStage stage, string file,
        out uint[] varyings)

    {
        CheckImageSamplers(spirv, file);

        using var ctx = ContextHandle.Create();
        LoadSPIRV(spirv, ctx, out var compiler, out var resources);

        uint textureSet = stage == ShaderStage.Fragment ? 2U : 0U;
        uint uniformSet = stage == ShaderStage.Fragment ? 3U : 1U;

        spvc_reflected_resource* reflectedResources;

        nuint numTextureSamplers;
        nuint numSeparateSamplers = 0;
        RC(ctx, Spvc.resources_get_resource_list_for_type(resources, spvc_resource_type.SampledImage, &reflectedResources, &numTextureSamplers));
        uint maxTextureSampler = 0;
        for (nuint i = 0; i < numTextureSamplers; i++)
        {
            var set = Spvc.compiler_get_decoration(compiler, reflectedResources[i].id, SpvDecoration.SpvDecorationDescriptorSet);
            if (set != textureSet)
            {
               DescError(file, compiler, stage, reflectedResources[i].id, textureSet, set);
            }
            var binding = Spvc.compiler_get_decoration(compiler, reflectedResources[i].id, SpvDecoration.SpvDecorationBinding);
            maxTextureSampler = Math.Max(maxTextureSampler, binding);
        }

        uint separateSamplers = 0;
        if (numTextureSamplers == 0)
        {
            RC(ctx, Spvc.resources_get_resource_list_for_type(resources, spvc_resource_type.SeparateSamplers, &reflectedResources, &numSeparateSamplers));
            numTextureSamplers = numSeparateSamplers;
            for (nuint i = 0; i < numSeparateSamplers; i++)
            {
                var binding = Spvc.compiler_get_decoration(compiler, reflectedResources[i].id, SpvDecoration.SpvDecorationBinding);
                maxTextureSampler = Math.Max(maxTextureSampler, binding);
                separateSamplers |= (1U << (int)binding);
            }
        }

        nuint numStorageTextures;
        RC(ctx, Spvc.resources_get_resource_list_for_type(resources, spvc_resource_type.StorageImage, &reflectedResources, &numStorageTextures));

        for (nuint i = 0; i < numStorageTextures; i++)
        {
            var set = Spvc.compiler_get_decoration(compiler, reflectedResources[i].id, SpvDecoration.SpvDecorationDescriptorSet);
            if (set != textureSet)
            {
                DescError(file, compiler, stage, reflectedResources[i].id, textureSet, set);
            }
        }

        nuint numSeparateImages;
        RC(ctx,
            Spvc.resources_get_resource_list_for_type(resources, spvc_resource_type.SeparateImage, &reflectedResources,
                &numSeparateImages));
        for (nuint i = 0; i < numSeparateImages; i++)
        {
            var binding = Spvc.compiler_get_decoration(compiler, reflectedResources[i].id, SpvDecoration.SpvDecorationBinding);
            separateSamplers &= ~(1U << (int)binding);
        }
        if (separateSamplers != 0)
        {
            throw new ShaderCompilerException(ShaderError.InvalidBinding, file, 0, 0,
                "Shader contains samplers without corresponding texture.");
        }
        numStorageTextures += (numSeparateImages - numSeparateSamplers);

        if (numStorageTextures > 0)
        {
            // Remove if Librelancer ever supports storage textures.
            // Needs to be SDL_GPU-only due to requiring GL 4.2
            throw new ShaderCompilerException(ShaderError.UnsupportedFeature, file, 0, 0,
                $"Storage images are not supported");
        }

        var numSamplers = numTextureSamplers > 0 ? maxTextureSampler + 1 : (uint)numTextureSamplers;

        nuint numStorageBuffers;
        RC(ctx, Spvc.resources_get_resource_list_for_type(resources, spvc_resource_type.StorageBuffer, &reflectedResources, &numStorageBuffers));

        List<uint> storageDescriptors = new();
        List<string> storageNames = new();

        for (nuint i = 0; i < numStorageBuffers; i++)
        {
            var set = Spvc.compiler_get_decoration(compiler, reflectedResources[i].id, SpvDecoration.SpvDecorationDescriptorSet);
            if (set != textureSet)
            {
                DescError(file, compiler, stage, reflectedResources[i].id, textureSet, set);
            }
            var binding = Spvc.compiler_get_decoration(compiler, reflectedResources[i].id, SpvDecoration.SpvDecorationBinding);
            if (binding < numSamplers)
            {
                throw new ShaderCompilerException(ShaderError.InvalidDescriptorSet, file, 0, 0,
                    $"Storage Buffer {binding} needs to appear after samplers (min index {numSamplers})");
            }
            storageNames.Add(Spvc.compiler_get_name(compiler, reflectedResources[i].id));
            storageDescriptors.Add(binding);
        }

        storageDescriptors.Sort();
        var nextStorageBuffer = numTextureSamplers > 0 ? maxTextureSampler + 1 : 0;
        int nonCameraBuffers = 0;
        Dictionary<Descriptor, Descriptor> descriptorRemap = new();
        uint[] storageBuffers = new uint[numStorageBuffers];
        int storeIndex = 0;
        bool cameraBuffer = false;
        foreach (var d in storageDescriptors)
        {
            var newDesc = new Descriptor(textureSet, nextStorageBuffer++);
            descriptorRemap[new(textureSet, d)] = newDesc;
            storageBuffers[storeIndex++] = d;
            if (d != CameraBinding)
                nonCameraBuffers++;
            else
                cameraBuffer = true;
        }

        nuint numUniformBuffers;
        RC(ctx, Spvc.resources_get_resource_list_for_type(resources, spvc_resource_type.UniformBuffer, &reflectedResources, &numUniformBuffers));

        var uniformDescriptors = new List<UniformDescriptor>((int)numUniformBuffers);
        uint offsetUniformsSize = 0;
        for (nuint i = 0; i < numUniformBuffers; i++)
        {
            var uniform = reflectedResources[i];
            var set = Spvc.compiler_get_decoration(compiler, uniform.id, SpvDecoration.SpvDecorationDescriptorSet);
            if (set != uniformSet)
            {
                DescError(file, compiler, stage, reflectedResources[i].id, uniformSet, set);
            }
            var binding = Spvc.compiler_get_decoration(compiler, uniform.id, SpvDecoration.SpvDecorationBinding);
            nuint sz;
            RC(ctx, Spvc.compiler_get_declared_struct_size(compiler, Spvc.compiler_get_type_handle(compiler, uniform.base_type_id), &sz));
            if (binding == StorageOffsetBinding)
            {
                offsetUniformsSize = (uint)sz;
            }
            else
            {
                uniformDescriptors.Add(new(set, binding, (uint)sz));
            }
        }

        uniformDescriptors.Sort((x, y) => x.Binding.CompareTo(y.Binding));
        var uniformBuffers = new UniformBuffer[uniformDescriptors.Count];
        for (int i = 0; i < uniformDescriptors.Count; i++)
        {
            if (uniformDescriptors[i].Binding != (uint)i)
            {
                descriptorRemap.Add(new(uniformDescriptors[i].Set, uniformDescriptors[i].Binding),
                    new(uniformDescriptors[i].Set, (uint)i));
            }
            uniformBuffers[i] = new(uniformDescriptors[i].Binding, uniformDescriptors[i].SizeInBytes);
        }

        if (nonCameraBuffers > 0 && offsetUniformsSize == 0)
        {
            throw new ShaderCompilerException(ShaderError.MissingDescriptorSet, file, 0, 0,
                $"Storage Buffers require a uniform block at index STORAGE_OFFSET ({string.Join(", ", storageNames)}). Make sure FromBuffer is used");
        }

        int uniformCount = uniformBuffers.Length;

        if (offsetUniformsSize > 0)
        {
            // STORAGE_OFFSET uniform lives at maxUniform + 1
            // Implied
            descriptorRemap[new(uniformSet, StorageOffsetBinding)] = new(uniformSet, (uint)uniformBuffers.Length);
            uniformCount++;
        }

        if (uniformCount > 4)
        {
            throw new ShaderCompilerException(ShaderError.UniformOverflow, file, 0, 0,
                offsetUniformsSize > 0
                ? "Shader references more than 4 uniform blocks (one used for storage buffers)."
                : "Shader references more than 4 uniform blocks");
        }

        uint inputsPresent = 0;

        List<uint> shaderInputs = new();
        List<uint> shaderOutputs = new();
        nuint numVaryings;
        RC(ctx,Spvc.resources_get_resource_list_for_type(resources, spvc_resource_type.StageInput, &reflectedResources, &numVaryings));
        for (nuint i = 0; i < numVaryings; i++)
        {
            var name = Spvc.compiler_get_name(compiler, reflectedResources[i].id).Replace(".", "_");
            if (!Spvc.compiler_has_decoration(compiler, reflectedResources[i].id, SpvDecoration.SpvDecorationLocation))
            {
                throw new Exception($"{name} does not have binding information");
            }
            var binding = Spvc.compiler_get_decoration(compiler, reflectedResources[i].id, SpvDecoration.SpvDecorationLocation);
            inputsPresent |= (1U << (int)binding);
            shaderInputs.Add(binding);
        }
        RC(ctx,Spvc.resources_get_resource_list_for_type(resources, spvc_resource_type.StageOutput, &reflectedResources, &numVaryings));
        for (nuint i = 0; i < numVaryings; i++)
        {
            var name = Spvc.compiler_get_name(compiler, reflectedResources[i].id).Replace(".", "_");
            if (!Spvc.compiler_has_decoration(compiler, reflectedResources[i].id, SpvDecoration.SpvDecorationLocation))
            {
                throw new Exception($"{name} does not have binding information");
            }
            var binding = Spvc.compiler_get_decoration(compiler, reflectedResources[i].id, SpvDecoration.SpvDecorationLocation);
            shaderOutputs.Add(binding);
        }


        var processed = descriptorRemap.Count > 0
            ? RemapDescriptors(spirv, descriptorRemap)
            : spirv;

        shaderOutputs.Sort();
        shaderInputs.Sort();

        varyings = stage == ShaderStage.Vertex ? shaderOutputs.ToArray() : shaderInputs.ToArray();

        return new ReflectedShader(file, "main", uniformBuffers.ToArray(), storageBuffers, cameraBuffer, processed)
        {
            NumSamplers = numSamplers,
            NumStorageTextures = (uint)numStorageTextures,
            InputsPresent = inputsPresent
        };
    }
}
