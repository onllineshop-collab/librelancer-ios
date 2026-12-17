using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;
using LibreLancer.Data.GameData;
using LibreLancer.Graphics;

namespace LibreLancer.Render;

public class LightingBuffer : IDisposable
{
    public StorageBuffer LightsStorage;
    public int MaxLights = 1024;
    record struct ArrayInstance(int Start, int Count);
    private Dictionary<Lighting.LightsArray, ArrayInstance> arrayIndices = new();

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    private struct PackedLight
    {
        public Vector3 Position;
        public float Type;
        public Color3f Diffuse;
        public float Range;
        public Color3f Ambient;
        private float _padding0;
        public Vector3 Attentuation;
        private float _padding1;
        public Vector3 Direction;
        private float _padding2;
        public float Spotlight;
        public float Falloff;
        public float Theta;
        public float Phi;
    }

    private int idx;

    public unsafe LightingBuffer(RenderContext rstate)
    {
        LightsStorage = new(rstate, MaxLights, sizeof(PackedLight));
        // Set default buffer state, 1x null light at 0
        LightsStorage.BeginStreaming();
        LightsStorage.Data<PackedLight>(0) = default;
        LightsStorage.EndStreaming(LightsStorage.Stride);
    }

    public void BeginStreaming()
    {
        LightsStorage.BeginStreaming();
        LightsStorage.Data<PackedLight>(0) = default;
        arrayIndices.Clear();
        idx = LightsStorage.GetAlignedOffset(LightsStorage.Stride);
    }

    static float TypeIndex(LightKind lt) => lt switch
    {
        LightKind.Point => 1,
        LightKind.Spotlight => 1,
        LightKind.PointAttenCurve => 2,
        LightKind.Directional => 0,
        _ => throw new ArgumentOutOfRangeException(nameof(lt))
    };

    void AddLight(ref RenderLight lt)
    {
        if (idx + LightsStorage.Stride > LightsStorage.SizeInBytes)
            throw new Exception("Lighting overflow");
        LightsStorage.Data<PackedLight>(idx) = new()
        {
            Type = TypeIndex(lt.Kind),
            Position = lt.Position,
            Attentuation = lt.Attenuation,
            Direction = lt.Direction,
            Diffuse = lt.Color,
            Ambient = lt.Ambient,
            Range = lt.Range,
            Spotlight = lt.Kind == LightKind.Spotlight ? 1 : 0,
            Theta = MathF.Cos(MathHelper.DegreesToRadians(lt.Theta) * 0.5f),
            Phi = MathF.Cos(MathHelper.DegreesToRadians(lt.Phi) * 0.5f),
            Falloff = lt.Falloff
        };
        idx += LightsStorage.Stride;
    }

    public LightingInstance PushNoCache(ref Lighting lighting)
    {
        var data = new ShaderLightingUniform
        {
            UseLighting = 1,
            // fog
            FogMode = (float) lighting.FogMode,
            FogRange = lighting.FogRange,
            FogColor = lighting.FogColor,
            AmbientColor = lighting.Ambient
        };
        if (lighting.SourceLighting == null ||
            lighting.Lights.SourceEnabled == default)
        {
            data.LightCount = 0;
            return new(data, 0);
        }
        int enabledCount = 0;
        idx = LightsStorage.GetAlignedOffset(idx);
        int start = idx;
        for (var i = 0; i < lighting.SourceLighting.Lights.Count; i++)
        {
            if (!lighting.Lights.SourceEnabled[i])
            {
                continue;
            }
            AddLight(ref lighting.SourceLighting.Lights[i].Light);
            enabledCount++;
        }
        data.LightCount = enabledCount;
        return new(data, start);
    }

    public LightingInstance PushShaderData(ref Lighting lighting)
    {
        var data = new ShaderLightingUniform
        {
            UseLighting = 1,
            // fog
            FogMode = (float) lighting.FogMode,
            FogRange = lighting.FogRange,
            FogColor = lighting.FogColor,
            AmbientColor = lighting.Ambient
        };
        if (lighting.SourceLighting == null ||
            lighting.Lights.SourceEnabled == default)
        {
            data.LightCount = 0;
            return new(data, 0);
        }

        if (!arrayIndices.TryGetValue(lighting.Lights, out var instance))
        {
            var ltInstance = PushNoCache(ref lighting);
            instance = new(ltInstance.BufferOffset, (int)ltInstance.Uniform.LightCount);
            arrayIndices[lighting.Lights] = instance;
        }
        data.LightCount = instance.Count;
        return new(data, instance.Start);
    }

    public void Bind(ref LightingInstance instance)
    {
        LightsStorage.BindTo(10, instance.BufferOffset, Math.Max((int)instance.Uniform.LightCount, 1) * LightsStorage.Stride);
    }

    public void EndStreaming()
    {
        LightsStorage.EndStreaming(idx);
        idx = 0;
    }

    public void Dispose()
    {
        LightsStorage.Dispose();
    }
}

public struct LightingInstance(ShaderLightingUniform uniform, int offset)
{
    public ShaderLightingUniform Uniform = uniform;
    public int BufferOffset = offset;

    public static LightingInstance Empty = default;
};

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct ShaderLightingUniform
{
    public static ShaderLightingUniform Empty = default;

    public Vector2 FogRange;
    public float UseLighting;
    public float FogMode;
    public Color3f AmbientColor;
    public float LightCount;
    public Color3f FogColor;
    public float _padding;
}
