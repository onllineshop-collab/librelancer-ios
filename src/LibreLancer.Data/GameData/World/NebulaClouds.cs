using System.Numerics;

namespace LibreLancer.Data.GameData.World;

public class NebulaClouds
{
    public WeightedRandomCollection<string> Shapes;
    public Color3f ColorA;
    public Color3f ColorB;
    public int PuffRadius;
    public int Count;
    public int MaxDistance;
    public Vector2 FadeDistance;
    public float MaxAlpha;
    public float Drift;


    public float LightningDuration;
    public float LightningGap;
    public float LightningIntensity;
    public Color3f LightningColor;

    public NebulaClouds Clone()
    {
        var n = ((NebulaClouds)MemberwiseClone());
        n.Shapes = Shapes.Clone();
        return n;
    }
}
