using System.Numerics;

namespace LibreLancer.Render;

public struct DirectionalLight(Vector3 direction, Color3f color)
{
    public Vector3 Direction = direction;
    public Color3f Color = color;
}
