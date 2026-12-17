using System.Collections.Generic;
using LibreLancer.Graphics;
using LibreLancer.Graphics.Vertices;
using LibreLancer.Shaders;

namespace LibreLancer.Render.Materials;


public class ParticleBeamMaterial(StorageBuffer buffer) : RenderMaterial(null)
{
    public List<(Texture texture, ushort blendMode, bool rotate, int offset, int length)> Parameters = [];

    public StorageBuffer Buffer = buffer;


    public int AddParameters(Texture texture, ushort blendMode, bool rotate, int offset, int length)
    {
        Parameters.Add((texture, blendMode, rotate, offset, length));
        return Parameters.Count - 1;
    }

    public override void Use(RenderContext rstate, IVertexType vertextype, ref ShaderLightingUniform lights, int userData)
    {
        var shader = AllShaders.ParticleBeam.Get(0);
        rstate.Textures[0] = Parameters[userData].texture;
        rstate.Samplers[0] = new SamplerState(rstate.PreferredFilterLevel, WrapMode.ClampToEdge, WrapMode.ClampToEdge);
        int dk = Parameters[userData].rotate ? 1 : 0;
        shader.SetUniformBlock(3, ref dk);
        rstate.BlendMode = Parameters[userData].blendMode;
        rstate.Shader = shader;
        Buffer.BindTo(9, Parameters[userData].offset,  Parameters[userData].length);
    }

    public override bool IsTransparent => true;

    public override bool DisableCull => true;
}
