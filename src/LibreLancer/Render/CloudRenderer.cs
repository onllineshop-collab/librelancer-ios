using System;
using System.Numerics;
using LibreLancer.Data;
using LibreLancer.Data.GameData.World;
using LibreLancer.Graphics;
using LibreLancer.Resources;

namespace LibreLancer.Render;

public class CloudRenderer
{
    public NebulaClouds Clouds;
    public NebulaRenderer Nebula;
    private Puff[] puffs;
    private TextureShape[] shapes;
    private Texture2D?[] textures;

    public const float OpaqueThreshold = 0.1f; // Opaque at 10% distance into the zone
    public const float AllPuffsThreshold = 0.3f; //Render complete count 30% into the zone, interpolate down otherwise
    public const float SpawnAllThreshold = 0.3f; //Puffs not culled by zone boundaries 30% into the zone.

    struct Puff
    {
        public bool Spawned;
        public bool Hidden;
        public Vector3 Position;
        public Vector3 Velocity;
        public Color3f Color;
        public double LightningTimer;
        public float Radius;
        public int Shape;
    }

    private float puffSphereRadius;
    private float spawnOffset;




    public CloudRenderer(
        NebulaRenderer nebula,
        NebulaClouds clouds,
        TexturePanelCollection sprites,
        Random random)
    {
        Nebula = nebula;
        Clouds = clouds;
        puffs = new Puff[clouds.Count];
        shapes = new TextureShape[clouds.Shapes.Count];
        textures = new Texture2D[clouds.Shapes.Count];
        for (int i = 0; i < clouds.Shapes.Count; i++)
        {
            shapes[i] = sprites.GetShape(clouds.Shapes.Items[i]);
        }
        // Fill precalculated properties
        for (int i = 0; i < puffs.Length; i++)
        {
            ref var puff = ref puffs[i];
            puff.Color = Easing.EaseColorRGB(EasingTypes.Linear, random.NextSingle(), 0, 1, Clouds.ColorA, Clouds.ColorB);
            puff.Radius = random.NextFloat(0.8f, 1.2f) * Clouds.PuffRadius;
            puff.Shape = Clouds.Shapes.GetNextIndex(random);
            VariedTimer.Start(ref puff.LightningTimer, Clouds.LightningDuration, Clouds.LightningGap, random);
        }
        puffSphereRadius = Clouds.MaxDistance * 0.5f + Clouds.PuffRadius;
        var maxPuffR = 1.2f * Clouds.PuffRadius;

        float coneTangent = MathF.Tan(MathHelper.DegreesToRadians(35f));
        float maxPuffClearance = (puffSphereRadius * 0.8f) / coneTangent - Clouds.FadeDistance.X;
        float minPuffClearance = (coneTangent * Clouds.FadeDistance.X + maxPuffR * 1.2f) * 1.25f;
        float puffVisibleDepth =
            minPuffClearance > puffSphereRadius
                ? maxPuffClearance
                : MathF.Sqrt(puffSphereRadius * puffSphereRadius - minPuffClearance * minPuffClearance);
        float nearPuffOffset = MathF.Min(puffVisibleDepth, maxPuffClearance);
        spawnOffset = MathF.Max(0f, nearPuffOffset + Clouds.FadeDistance.X - puffSphereRadius);
    }

    private bool canRender = false;



    public void Update(
        double elapsed,
        ICamera camera,
        float zonePercent,
        uint noiseFrame,
        Random random)
    {

        var maxCount = (int)(MathHelper.Clamp(zonePercent / AllPuffsThreshold, 0, 1) * puffs.Length);
        int currentSpawned = 0;

        var view = camera.View;
        if (!Matrix4x4.Invert(view, out var invView))
        {
            canRender = false;
            return;
        }
        var sphereCenter = Vector3.Transform(new Vector3(0, 0, -spawnOffset), invView);
        var zoneAlpha = MathHelper.Clamp(zonePercent / OpaqueThreshold, 0, 1);
        var cull = puffSphereRadius * puffSphereRadius * 1.02f;
        for (int i = 0; i < puffs.Length; i++)
        {
            if (zoneAlpha <= 0)
            {
                puffs[i].Spawned = false;
                puffs[i].Hidden = true;
            }
            if (!puffs[i].Spawned)
                continue;
            if (Vector3.DistanceSquared(sphereCenter, puffs[i].Position) > cull)
            {
                puffs[i].Spawned = false;
                puffs[i].Hidden = true;
            }
            else
            {
                currentSpawned++;
            }
        }
        for (int i = 0; i < puffs.Length; i++)
        {
            ref var p = ref puffs[i];
            if (!p.Spawned && currentSpawned < maxCount)
            {
                SpawnPuff(ref p, sphereCenter, zonePercent, random, true);
                if (p.Spawned)
                    currentSpawned++;
            }
            if (p.Spawned && !p.Hidden)
            {
                VariedTimer.Timestep(ref puffs[i].LightningTimer, elapsed,
                    Clouds.LightningDuration, Clouds.LightningGap, random);
                puffs[i].Position += (float)elapsed * puffs[i].Velocity;
            }
        }

        canRender = currentSpawned > 0;
    }



    public void Draw(
        Billboards billboards,
        ResourceManager resources,
        float zonePercent,
        uint noiseFrame)
    {
        if (!canRender)
            return;

        var zoneAlpha = MathHelper.Clamp(zonePercent / OpaqueThreshold, 0, 1);

        var view = billboards.Camera.View;
        float nearFadeRecip = 1f / (Clouds.FadeDistance.Y - Clouds.FadeDistance.X);

        float sphereCenterZ = spawnOffset + puffSphereRadius;

        float sphereRadiusSquared = puffSphereRadius * puffSphereRadius;
        float innerSphereRadius = puffSphereRadius * 0.7f;
        float innerSphereRadiusSquared = innerSphereRadius * innerSphereRadius;

        float sphereFadeRecip = 1f / (sphereRadiusSquared - innerSphereRadiusSquared);

        for (int i = 0; i < textures.Length; i++)
        {
            textures[i] = resources.FindTexture(shapes[i].Texture) as Texture2D;
        }

        for (int i = 0; i < puffs.Length; i++)
        {
            ref var p = ref puffs[i];
            if (!p.Spawned || p.Hidden)
                continue;

            var viewPosition = Vector3.Transform(p.Position, view);
            float viewSpaceDepth = -viewPosition.Z;

            if (viewSpaceDepth < Clouds.FadeDistance.X)
                continue;

            float alpha = zoneAlpha * Clouds.MaxAlpha;

            if (viewSpaceDepth > sphereCenterZ * 0.8f)
            {
                float distanceSquared = Vector3.DistanceSquared(
                    new Vector3(0f, 0f, -sphereCenterZ),
                    viewPosition
                );

                if (distanceSquared > sphereRadiusSquared)
                    continue;

                if (distanceSquared > innerSphereRadiusSquared)
                {
                    alpha *= (sphereRadiusSquared - distanceSquared) * sphereFadeRecip;
                }
            }

            if (viewSpaceDepth < Clouds.FadeDistance.Y)
                alpha *= (viewSpaceDepth - Clouds.FadeDistance.X) * nearFadeRecip;

            if (alpha < 0.01f) //won't be visible, don't submit draw
                continue;

            var color = p.Color;
            if (p.LightningTimer > 0)
            {
                var noise = RenderNoise.SampleLightning((int)(noiseFrame + i * 12));
                color += Clouds.LightningColor * (noise * Clouds.LightningIntensity);
                color = Color3f.Clamp(color, Color3f.Black, Color3f.White);
            }

            var shape = shapes[p.Shape];
            var t = textures[p.Shape];
            if (t == null)
                continue;
            billboards.Draw(
                t,
                p.Position,
                new Vector2(p.Radius * 2),
                new(color, alpha),
                new Vector2(shape.Dimensions.X, shape.Dimensions.Y),
                new Vector2(shape.Dimensions.X + shape.Dimensions.Width, shape.Dimensions.Y),
                new Vector2(shape.Dimensions.X, shape.Dimensions.Y + shape.Dimensions.Height),
                new Vector2(shape.Dimensions.X + shape.Dimensions.Width, shape.Dimensions.Y + shape.Dimensions.Height),
                0,
                SortLayers.OBJECT
            );
        }
    }

    public void OnCameraJump(ICamera camera, float zonePercent, Random random)
    {
        var view = camera.View;
        Matrix4x4.Invert(view, out var invView);
        var sphereCenter = Vector3.Transform(new Vector3(0, 0, -spawnOffset), invView);
        for (int i = 0; i < puffs.Length; i++)
        {
            SpawnPuff(ref puffs[i], sphereCenter, zonePercent, random, false);
        }
    }

    void SpawnPuff(ref Puff puff,
        Vector3 sphereCentre,
        float zonePercent,
        Random random,
        bool onSphere)
    {
        if (onSphere)
            puff.Position = sphereCentre + random.NextOnUnitSphere() * puffSphereRadius;
        else
            puff.Position = sphereCentre + random.NextInsideSphere(puffSphereRadius);
        puff.Velocity = random.NextUnitVector() * Clouds.Drift;
        puff.Spawned = zonePercent >= SpawnAllThreshold ||
                       Nebula.Nebula.Zone!.ContainsPoint(puff.Position);
        if (puff.Spawned)
        {
            puff.Hidden = Nebula.InExclusionZone(puff.Position);
        }
    }
}
