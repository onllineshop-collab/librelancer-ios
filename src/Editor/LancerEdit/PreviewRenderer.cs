using System;
using System.Collections.Generic;
using System.Numerics;
using LibreLancer;
using LibreLancer.Data.GameData;
using LibreLancer.Graphics;
using LibreLancer.Render;
using LibreLancer.Render.Cameras;
using LibreLancer.Resources;
using LibreLancer.Utf.Mat;
using LibreLancer.World;
using LibreLancer.World.Equipments;

namespace LancerEdit;

public class PreviewRenderer : IDisposable
{
    static SystemLighting lighting;
    static PreviewRenderer()
    {
        lighting = new SystemLighting();
        lighting.Lights.Add(new DynamicLight()
        {
            Light = new RenderLight()
            {
                Kind = LightKind.Directional,
                Direction = new Vector3(0, -1, 0),
                Color = Color3f.White
            }
        });
        lighting.Lights.Add(new DynamicLight()
        {
            Light = new RenderLight()
            {
                Kind = LightKind.Directional,
                Direction = new Vector3(0, 0, 1),
                Color = Color3f.White
            }
        });
    }

    private MainWindow win;
    private GameResourceManager resources;
    private LookAtCamera camera;
    private SystemRenderer renderer;
    private DepthBuffer? depthTarget;

    public GameResourceManager Resources => resources;
    public PreviewRenderer(MainWindow win, GameResourceManager resources)
    {
        this.win = win;
        this.resources = resources;
        camera = new LookAtCamera();
        renderer = new SystemRenderer(camera, resources, win);
        renderer.NullColor = new Color4(56, 57, 58, 255);
        renderer.SystemLighting = lighting;
    }

    public Texture2D Render(Asteroid asteroid, int width, int height)
    {
        var mdl = asteroid.ModelFile.LoadFile(resources, MeshLoadMode.GPU | MeshLoadMode.NoCollision);
        var radius = 10f;
        if (mdl.Drawable is IRigidModelFile rmf)
        {
            radius = rmf.CreateRigidModel(true, resources).GetRadius();
        }
        if (mdl.Drawable is SphFile)
        {
            radius *= 1.17f; //render planets a little smaller, looks better
        }
        var mat = Matrix4x4.CreateFromYawPitchRoll(2.62f, -0.24f, 0);
        var res = Vector3.Transform(new Vector3(0, 0, radius* 2.35f), mat);
        camera.Update(width, height, res, Vector3.Zero);
        var world = new GameWorld(renderer, null, resources, null, false);
        var obj = new GameObject(mdl, resources, true, false);
        obj.SetTransform(Transform3D.Identity);
        world.AddObject(obj);
        return RenderWorldAndDispose( world, width, height);
    }

    Texture2D RenderWorldAndDispose(GameWorld world, int width, int height)
    {
        var restoreTarget = win.RenderContext.RenderTarget;
        if (depthTarget == null ||
            depthTarget?.Width  != width ||
            depthTarget?.Height != height)
        {
            depthTarget?.Dispose();
            depthTarget = new DepthBuffer(win.RenderContext, width, height);
        }
        var renderTarget = new RenderTarget2D(win.RenderContext, width, height, depthTarget, false);
        win.RenderContext.RenderTarget = renderTarget;
        win.RenderContext.PushViewport(0, 0, width, height);
        win.RenderContext.Cull = true;
        //Update preview world
        // This is a hack, to be fixed when ObjectRenderer and RenderUpdate are next
        // refactored.
        foreach (var obj in world.Objects)
        {
            foreach (var c in obj.EquipmentOfType<AttachedEffect>())
            {
                c.Particles?.Instance?.Pool = renderer.FxPool;
            }
        }
        world.Update(1 / 60.0f);
        for(int i = 0; i < 60; i++)
            world.RenderUpdate(1 / 30.0f);
        renderer.Draw(width, height);
        //Clean state
        win.RenderContext.PopViewport();
        win.RenderContext.DepthEnabled = false;
        win.RenderContext.BlendMode = BlendMode.Normal;
        win.RenderContext.Cull = false;
        win.RenderContext.RenderTarget = restoreTarget;
        renderTarget.Dispose(true);
        world.Dispose();
        return renderTarget.Texture;
    }

    public Texture2D Render(Archetype archetype, int width, int height)
    {
        var world = new GameWorld(renderer, null, resources, null, false);
        var mdl = archetype.ModelFile?.LoadFile(resources, MeshLoadMode.GPU | MeshLoadMode.NoCollision)?.Drawable;
        if (mdl != null)
        {
            var radius = 10f;
            if (mdl is IRigidModelFile rmf)
            {
                radius = rmf.CreateRigidModel(true, resources).GetRadius();
            }
            if (mdl is SphFile)
            {
                radius *= 1.17f; //render planets a little smaller, looks better
            }

            var mat = Matrix4x4.CreateFromYawPitchRoll(2.62f, -0.24f, 0);
            var res = Vector3.Transform(new Vector3(0, 0, radius* 2.35f), mat);
            camera.Update(width, height, res, Vector3.Zero);
            var obj = new GameObject(archetype, null, resources, true, false);
            if (archetype.Loadout != null)
                obj.SetLoadout(archetype.Loadout, resources, null, EquipmentType.Editor);
            obj.SetTransform(Transform3D.Identity);
            world.AddObject(obj);
            obj.Register(world); //no physics but register method called
        }
        else
        {
            camera.Update(width, height, Vector3.UnitZ, Vector3.Zero);
        }
        return RenderWorldAndDispose( world, width, height);
    }

    public void Dispose()
    {
        renderer.Dispose();
        depthTarget?.Dispose();
    }
}
