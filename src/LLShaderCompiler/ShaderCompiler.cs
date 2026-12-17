using System.Security.Cryptography;
using System.Text;
using LLShaderCompiler.SPIRVCross;

namespace LLShaderCompiler;

public static class ShaderCompiler
{
    public static async Task Compile(string inputFile, string outputFile, string dumpFolder, bool verbose)
    {
        var shader = await ShaderInfo.FromFile(inputFile);

        if(verbose)
            Console.WriteLine(inputFile);

        if (!string.IsNullOrWhiteSpace(dumpFolder))
        {
            Directory.CreateDirectory(dumpFolder);
        }

        var permutations = FeatureHelper.AllPermutations(shader.Features.Select(x => x.Mask)).ToArray();
        var hashPermutations = new (SHAHash Vertex, SHAHash Fragment)[permutations.Length];

        if(verbose)
            Console.WriteLine($"{inputFile} generating permutations");

        await Parallel.ForEachAsync(permutations, async (permutation, _) =>
        {
            var defines = GetDefines(shader, permutation);
            var idx = Array.IndexOf(permutations, permutation);
            var vertex = await DXC.GetShaderHash(shader.VertexSource, ShaderStage.Vertex, defines);
            var fragment = await DXC.GetShaderHash(shader.FragmentSource, ShaderStage.Fragment, defines);
            hashPermutations[idx] = (vertex, fragment);
        });

        Dictionary<SHAHash, ShaderVariant> vertexShaders = new();
        Dictionary<SHAHash, ShaderVariant> fragmentShaders = new();

        for (int i = 0; i < hashPermutations.Length; i++)
        {
            var defines = GetDefines(shader, permutations[i]);
            var (vertex, fragment) = hashPermutations[i];
            if (!vertexShaders.ContainsKey(vertex))
            {
                if(verbose)
                    Console.WriteLine($"Compiling vertex - {(defines.Count > 0 ? string.Join(", ", defines) : "default")}");
                vertexShaders[vertex] = await CompileHLSL(shader.VertexSource, ShaderStage.Vertex, defines);
            }
            if (!fragmentShaders.ContainsKey(fragment))
            {
                if(verbose)
                    Console.WriteLine($"Compiling fragment -  {(defines.Count > 0 ? string.Join(", ", defines) : "default")}");
                fragmentShaders[fragment] = await CompileHLSL(shader.FragmentSource, ShaderStage.Fragment, defines);
            }
        }

        if(verbose)
            Console.WriteLine($"{inputFile}: {permutations.Length} permutations. {vertexShaders.Count} vertex shaders, {fragmentShaders.Count} fragment shaders.");

        var allShaders = new BundledShader[permutations.Length];

        await Parallel.ForEachAsync(permutations, async (permutation, _) =>
        {
            var defines = GetDefines(shader, permutation);
            var idx = Array.IndexOf(permutations, permutation);

            if (verbose)
                Console.WriteLine($"Translating {(defines.Count > 0 ? string.Join(", ", defines) : "default")}.");

            var vertex = vertexShaders[hashPermutations[idx].Vertex];
            var fragment = fragmentShaders[hashPermutations[idx].Fragment];

            var reflectedVertex = await vertex.GetReflected();
            var reflectedFragment = await fragment.GetReflected();

            if (!vertex.Varyings.AsSpan().SequenceEqual(fragment.Varyings.AsSpan()))
            {
                throw new ShaderCompilerException(ShaderError.UnknownError, inputFile, 0, 0,
                    "Vertex and Fragment shaders do not have matching interface");
            }

            var reflected = new GPUProgram(reflectedVertex, reflectedFragment);
            var glCompiled = shader.NoLegacy
                ? null
                : GLTranslator.TranslateProgram(shader.FriendlyName, vertex.GLShader, fragment.GLShader);
            var dxilCompiled = new GPUProgram(await vertex.GetDXIL(), await fragment.GetDXIL());
            var mslCompiled = new GPUProgram(await vertex.GetMSL(), await fragment.GetMSL());

            if (!string.IsNullOrWhiteSpace(dumpFolder))
            {
                var ident = defines.Count > 0
                    ? string.Join(".", defines)
                    : "default";
                ident = Path.GetFileNameWithoutExtension(inputFile) + "." + ident;

                await File.WriteAllBytesAsync(Path.Combine(dumpFolder, $"{ident}.vert.spv"), reflected.Vertex.Code);
                await File.WriteAllBytesAsync(Path.Combine(dumpFolder, $"{ident}.frag.spv"), reflected.Fragment.Code);
                await File.WriteAllTextAsync(Path.Combine(dumpFolder, $"{ident}.vert.reflect.txt"),
                    reflected.Vertex.Describe());
                await File.WriteAllTextAsync(Path.Combine(dumpFolder, $"{ident}.frag.reflect.txt"),
                    reflected.Fragment.Describe());
                await File.WriteAllBytesAsync(Path.Combine(dumpFolder, $"{ident}.vert.dxil"),
                        dxilCompiled.Vertex.Code);
                await File.WriteAllBytesAsync(Path.Combine(dumpFolder, $"{ident}.frag.dxil"),
                        dxilCompiled.Fragment.Code);
                //Don't include terminating null in output
                await File.WriteAllTextAsync(Path.Combine(dumpFolder, $"{ident}.vert.msl"),
                    Encoding.UTF8.GetString(mslCompiled.Vertex.Code, 0, mslCompiled.Vertex.Code.Length - 1));
                await File.WriteAllTextAsync(Path.Combine(dumpFolder, $"{ident}.frag.msl"),
                    Encoding.UTF8.GetString(mslCompiled.Fragment.Code, 0, mslCompiled.Fragment.Code.Length - 1));
                if (!shader.NoLegacy)
                {
                    await File.WriteAllTextAsync(Path.Combine(dumpFolder, $"{ident}.vert.glsl"),
                        glCompiled!.VertexSource);
                    await File.WriteAllTextAsync(Path.Combine(dumpFolder, $"{ident}.frag.glsl"),
                        glCompiled!.FragmentSource);
                    await File.WriteAllTextAsync(Path.Combine(dumpFolder, $"{ident}.glreflect.txt"),
                        glCompiled.Describe());
                }
            }

            allShaders[idx] = new BundledShader(permutation, reflected, dxilCompiled, mslCompiled, glCompiled);
        });

        if(verbose)
            Console.WriteLine($"Packing output to {outputFile}");
        using var bundle = File.Create(outputFile);

        var sb = new StringBuilder();
        sb.Append(shader.VertexSource);
        sb.Append(shader.FragmentSource);
        sb.Append(shader.FriendlyName.ToUpperInvariant());
        foreach (var feature in shader.Features)
        {
            sb.Append($"F{feature.Feature}:{feature.Mask:X8}");
        }
        foreach (var def in shader.Defines)
            sb.Append($"D{def}");
        var identifier = SHA256.HashData(Encoding.UTF8.GetBytes(sb.ToString()));
        ShaderBundleWriter.Write(bundle, new ShaderBundle(identifier, allShaders));
    }

    static List<string> GetDefines(ShaderInfo shader, uint permutation)
    {
        List<string> defines = new List<string>();
        foreach (var f in shader.Features)
        {
            if ((permutation & f.Mask) == f.Mask)
            {
                defines.Add(f.Feature);
            }
        }
        return defines;
    }

    class ShaderVariant(ShaderStage stage, string filename, byte[] shader, byte[] glShader)
    {
        private SemaphoreSlim mutex = new(1);
        public byte[] Shader = shader;
        public byte[] GLShader = glShader;
        public ShaderStage Stage = stage;
        public string Filename = filename;

        public uint[] Varyings = [];

        private ReflectedShader? reflected;
        private ReflectedShader? dxil;
        private ReflectedShader? msl;

        public async Task<ReflectedShader> GetReflected()
        {
            await mutex.WaitAsync();
            try
            {
                if (reflected == null)
                    reflected = SpvcReflection.ReflectShader(Shader, Stage, Filename, out Varyings);
                return reflected;
            }
            finally
            {
                mutex.Release();
            }
        }

        public async Task<ReflectedShader> GetDXIL()
        {
            await mutex.WaitAsync();
            try
            {
                if (reflected == null)
                    throw new InvalidOperationException();
                if (dxil == null)
                    dxil = await DXILTranslator.TranslateShader(reflected, Stage);
                return dxil;
            }
            finally
            {
                mutex.Release();
            }
        }

        public async Task<ReflectedShader> GetMSL()
        {
            await mutex.WaitAsync();
            try
            {
                if (reflected == null)
                    throw new InvalidOperationException();
                if (msl == null)
                    msl = MSLTranslator.TranslateShader(reflected, Stage);
                return msl;
            }
            finally
            {
                mutex.Release();
            }
        }
    }

    private const string BufferLoadNoop = "#define FromBuffer(buffer, offset) (buffer[(offset)])";
    private const string BufferLoadOffset = "#define FromBuffer(buffer, offset) (buffer[buffer ## __Offset + (offset)])";
    static string CreateStorageOffsets(
        IEnumerable<string> buffers,
        IEnumerable<string> noopBuffers)
    {
        var sb = new StringBuilder();
        foreach (var buf in noopBuffers)
        {
            sb.AppendLine($"#define {buf}__Offset (0)");
        }
        sb.AppendLine(BufferLoadOffset)
            .AppendLine("cbuffer StorageOffset : register(STORAGE_OFFSET, UNIFORM_SPACE)")
            .AppendLine("{");
        foreach (var b in buffers)
        {
            sb.AppendLine($"    int {b}__Offset;");
        }
        sb.AppendLine("}");

        return sb.ToString();
    }

    static async Task<ShaderVariant> CompileHLSL(
        string sourceFile,
        ShaderStage stage,
        List<string> defines)
    {
        var gl = await DXC.CompileSPIRV(
            sourceFile,
            BufferLoadNoop,
            stage,
            true,false,
            defines);
        var usedStorage = SpvcReflection.GetStorageBuffers(gl);
        if (usedStorage.Length > 0)
        {
            var allBindings = await DXC.CompileSPIRV(sourceFile, BufferLoadNoop, stage, false, true, defines);
            var allStorage = SpvcReflection.GetStorageBuffers(allBindings);
            List<string> unusedStorage = new();
            foreach (var s in allStorage)
            {
                if (!usedStorage.Contains(s))
                {
                    unusedStorage.Add(s);
                }
            }
            return new (stage, sourceFile, await DXC.CompileSPIRV(
                sourceFile,
                CreateStorageOffsets(usedStorage, unusedStorage),
                stage,
                true, false, defines), gl);
        }

        return new(stage, sourceFile, gl, gl);
    }
}
