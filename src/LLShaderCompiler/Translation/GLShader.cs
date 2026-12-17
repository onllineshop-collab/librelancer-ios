using System.Text;

namespace LLShaderCompiler;

public record struct GLInputBinding(int Location, string Identifier);
public record struct GLTextureBinding(string Identifier, int Unit, int Sampler);

public record struct GLUniformBlock(int Location, string Identifier, int SizeBytes, bool Integer);

public record struct GLStorageBuffer(int Location, string Identifier, int MaxElements);

public class GLShader
{
    public List<GLInputBinding> Inputs = new();
    public List<GLTextureBinding> Textures = new();
    public List<GLStorageBuffer> Buffers = new();
    public string VertexSource = null!;
    public string FragmentSource = null!;

    public List<GLUniformBlock> Uniforms = new();

    public string Describe()
    {
        var str = new StringBuilder();
        str.AppendLine("Storage Buffers:");
        foreach (var b in Buffers)
            str.AppendLine(b.ToString());
        str.AppendLine("Textures:");
        foreach (var t in Textures)
            str.AppendLine(t.ToString());
        str.AppendLine("Uniform Buffers:");
        foreach (var t in Uniforms)
            str.AppendLine(t.ToString());
        str.AppendLine("Inputs:");
        foreach (var i in Inputs)
            str.AppendLine(i.ToString());
        return str.ToString();
    }
}
