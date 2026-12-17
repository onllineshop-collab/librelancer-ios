using System.Text;

namespace LLShaderCompiler;

public record struct UniformBuffer(uint Binding, uint SizeInBytes);

public class ReflectedShader
{
    public string SourceFile;
    public uint InputsPresent;
    public uint NumSamplers;
    public uint NumStorageTextures;
    public uint[] StorageBuffers;
    public bool HasCameraBuffer;
    public UniformBuffer[] UniformBuffers;
    public string EntryPoint;
    public byte[] Code;

    public ReflectedShader(string sourceFile,
        string entryPoint,
        UniformBuffer[] uniformBuffers,
        uint[] storageBuffers,
        bool cameraBuffer,
        byte[] code)
    {
        SourceFile = sourceFile;
        EntryPoint = entryPoint;
        UniformBuffers = uniformBuffers;
        StorageBuffers = storageBuffers;
        HasCameraBuffer = cameraBuffer;
        Code = code;
    }

    public string Describe()
    {
        var str = new StringBuilder();
        str.AppendLine($"InputMask: {InputsPresent:X8}");
        str.AppendLine($"NumSamplers: {NumSamplers}");
        str.AppendLine($"NumStorageTextures: {NumStorageTextures}");
        foreach (var u in StorageBuffers)
            str.AppendLine(u.ToString());
        str.AppendLine($"HasCameraBuffer: {HasCameraBuffer}");
        foreach (var u in UniformBuffers)
            str.AppendLine(u.ToString());
        str.AppendLine($"EntryPoint: {EntryPoint}");
        return str.ToString();
    }

    public ReflectedShader CloneWithCode(byte[] code)
    {
        var n = (ReflectedShader)MemberwiseClone();
        n.Code = code;
        return n;
    }
}
