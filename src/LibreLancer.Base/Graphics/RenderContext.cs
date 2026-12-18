// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Reflection;
using System.Runtime.InteropServices;
using LibreLancer.Graphics.Backends;
using LibreLancer.Graphics.Vertices;

namespace LibreLancer.Graphics;

public enum DepthFunction
{
    Less,
    LessEqual,
    Always
}

//OpenGL Render States
public class RenderContext
{
    public long FrameNumber => frameNumber;
    private long frameNumber = 0;
    private Shader tintShader;
    internal Texture2D SMAAAreaTex;
    internal Texture2D SMAASearchTex;
    internal ShaderBundle SMAAEdgeDetection;
    internal ShaderBundle SMAABlendingWeightCalculation;
    internal ShaderBundle SMAANeighborhoodBlending;
    internal VertexBuffer FullScreenTriangle;

    public Color4 ClearColor { get; set; }

    public bool SupportsWireframe => impl.SupportsWireframe;

    public bool Wireframe
    {
        get => impl.Wireframe;
        set => impl.Wireframe = value;
    }

    public bool DepthEnabled
    {
        get => impl.DepthEnabled;
        set => impl.DepthEnabled = value;
    }

    private TextureFiltering _preferred = TextureFiltering.Trilinear;
    public TextureFiltering PreferredFilterLevel
    {
        get { return _preferred;  }
        set {
            if (value == TextureFiltering.Anisotropic && MaxAnisotropy == 0)
                _preferred = TextureFiltering.Trilinear;
            else
                _preferred = value;
        }
    }

    public int MaxAnisotropy => impl.MaxAnisotropy;
    public AntialiasMode MaxAntialias => impl.MaxAntialias;

    public int AnisotropyLevel
    {
        get => impl.AnisotropyLevel;
        set => impl.AnisotropyLevel = value;
    }

    public int[]? GetAnisotropyLevels()
    {
        if (MaxAnisotropy == 0)
        {
            return null;
        }

        var levels = new List<int>();
        int i = 2;
        while(i <= MaxAnisotropy)
        {
            levels.Add(i);
            i *= 2;
        }
        return levels.ToArray();
    }

    public bool DepthWrite
    {
        get => impl.DepthWrite;
        set => impl.DepthWrite = value;
    }
    public ushort BlendMode
    {
        get => impl.BlendMode;
        set => impl.BlendMode = value;
    }

    public DepthFunction DepthFunction
    {
        get => impl.DepthFunction;
        set => impl.DepthFunction = value;
    }

    public Vector2 DepthRange
    {
        get => impl.DepthRange;
        set => impl.DepthRange = value;
    }

    public bool ColorWrite
    {
        get => impl.ColorWrite;
        set => impl.ColorWrite = value;
    }
    public bool Cull
    {
        get => impl.CullEnabled;
        set => impl.CullEnabled = value;
    }

    public bool ScissorEnabled
    {
        get => impl.ScissorEnabled;
        private set => impl.ScissorEnabled = value;
    }

    public Rectangle ScissorRectangle
    {
        get => impl.ScissorRect;
        private set => impl.ScissorRect = value;
    }

    private RenderTarget? requestedRenderTarget;
    public RenderTarget? RenderTarget
    {
        get => requestedRenderTarget;
        set
        {
            requestedRenderTarget = value;
            impl.RenderTarget = requestedRenderTarget?.Target;
        }
    }

    private Shader? requestedShader;
    public Shader? Shader
    {
        get => requestedShader;
        set
        {
            requestedShader = value;
            impl.Shader = value?.Backing;
        }
    }

    public CullFaces CullFace
    {
        get => impl.CullFaces;
        set => impl.CullFaces = value;
    }

    public bool StencilEnabled
    {
        get => impl.StencilEnabled;
        set => impl.StencilEnabled = value;
    }

    public StencilTest Stencil
    {
        get => impl.Stencil;
        set => impl.Stencil = value;
    }

    public int StencilReference
    {
        get => impl.StencilReference;
        set => impl.StencilReference = value;
    }


    public void SetIdentityCamera() => Backend.SetIdentityCamera();
    public void SetCamera(ICamera camera) => Backend.SetCamera(camera);

    public Renderer2D Renderer2D { get; }

    private IRenderContext impl;

    internal IRenderContext Backend => impl;

    public bool HasFeature(GraphicsFeature feature) => impl.HasFeature(feature);

    public TextureSlots Textures { get; private set; }
    public SamplerSlots Samplers { get; private set; }

    public TextureSlots VertexTextures { get; private set; }

    public SamplerSlots VertexSamplers { get; private set; }

    internal void TextureFreed(Texture texture)
    {
        for (int i = 0; i < 8; i++)
        {
            if (Textures[i] == texture)
                Textures[i] = null;
            if (VertexTextures[i] == texture)
                VertexTextures[i] = null;
        }
    }


    internal RenderContext (IRenderContext impl)
    {
        this.impl = impl;
        FLLog.Info("Render", "RenderContext: begin");
        PreferredFilterLevel = TextureFiltering.Trilinear;
        Renderer2D = new Renderer2D(this);
        FLLog.Info("Render", "RenderContext: Renderer2D ready");
        Textures = new(this, false);
        Samplers = new(this, false);
        VertexTextures = new(this, true);
        VertexSamplers = new(this, true);
        SetIdentityCamera();
        FLLog.Info("Render", "RenderContext: shaders FSTint");
        tintShader = ShaderBundle.FromResource<RenderContext>(this, "FSTint.bin").Get(0);
        FLLog.Info("Render", "RenderContext: shaders SMAA");
        SMAAEdgeDetection = ShaderBundle.FromResource<RenderContext>(this, "SMAAEdgeDetection.bin");
        SMAABlendingWeightCalculation = ShaderBundle.FromResource<RenderContext>(this, "SMAABlendingWeightCalculation.bin");
        SMAANeighborhoodBlending = ShaderBundle.FromResource<RenderContext>(this, "SMAANeighborhoodBlending.bin");
        FLLog.Info("Render", "RenderContext: SMAA textures");
        using (var stream = typeof(RenderContext).Assembly.GetManifestResourceStream("LibreLancer.Shaders.AreaTexDX10.dds")!)
        {
            SMAAAreaTex = (Texture2D)ImageLib.DDS.FromStream(this, stream);
        }
        using (var stream = typeof(RenderContext).Assembly.GetManifestResourceStream("LibreLancer.Shaders.SearchTex.dds")!)
        {
            SMAASearchTex = (Texture2D)ImageLib.DDS.FromStream(this, stream);
        }

        FLLog.Info("Render", "RenderContext: FullScreenTriangle");
        FullScreenTriangle = new VertexBuffer(this, typeof(VertexPositionTexture), 3);
        FullScreenTriangle.SetData(new VertexPositionTexture[]
        {
            new(new(-1f, -1f, 0f), new(0f, 1f)),
            new(new(-1f, 3f, 0f), new(0f, -1f)),
            new(new(3f, -1f, 0f), new(2f, 1f))
        }, SetOption.Keep);
        FLLog.Info("Render", "RenderContext: done");
    }

    public Rectangle CurrentViewport => impl.Viewport;

    private Stack<Rectangle> viewports = new Stack<Rectangle>();
    private Stack<Rectangle> clips = new Stack<Rectangle>();

    public bool PushScissor(Rectangle clip, bool parentClip = true)
    {
        if(clips.Count > 0 && parentClip) {
            if (!Rectangle.Clip(clip, clips.Peek(), out var newRect))
            {
                return false;
            }
            ScissorRectangle = newRect;
            clips.Push(newRect);
            ScissorEnabled = true;
        }
        else
        {
            ScissorRectangle = clip;
            clips.Push(clip);
            ScissorEnabled = true;
        }
        return true;
    }

    public void EnablePipelineCaching() => Backend.EnablePipelineCaching(CachePath());
    static string CachePath()
    {
        string? directory;

        if (Platform.RunningOS == OS.Linux)
        {
            if (string.IsNullOrWhiteSpace(directory = Environment.GetEnvironmentVariable("XDG_CACHE_HOME")))
            {
                directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    ".cache");
            }
        }
        else
        {
            directory = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        }

        Directory.CreateDirectory(directory);
        return Path.Combine(directory,
            "librelancer." + Assembly.GetEntryAssembly()!.GetName().Name + ".pipelinecache.bin");
    }

    public bool ReplaceScissor(Rectangle newRect, bool parentClip = true)
    {
        if (clips.Count == 0)
            throw new InvalidOperationException();
        clips.Pop();
        return PushScissor(newRect, parentClip);
    }

    public void PopScissor()
    {
        if (clips.Count == 0)
            throw new InvalidOperationException();
        clips.Pop();
        if (clips.Count > 0)
        {
            ScissorRectangle = clips.Peek();
            ScissorEnabled = true;
        }
        else
        {
            ScissorEnabled = false;
        }
    }

    public void ClearScissor()
    {
        ScissorEnabled = false;
        clips.Clear();
    }


    public void PushViewport(Rectangle vp)
    {
        viewports.Push (vp);
        SetViewport(vp);
    }

    public void PushViewport(int x, int y, int width, int height)
    {
        PushViewport(new Rectangle(x,y,width,height));
    }

    public void ReplaceViewport(int x, int y, int width, int height)
    {
        if(viewports.Count >= 1)
            viewports.Pop ();
        PushViewport (x, y, width, height);
    }

    public void PopViewport()
    {
        viewports.Pop ();
        if (viewports.Count > 0) {
            var vp = viewports.Peek();
            SetViewport(new Rectangle(vp.X, vp.Y, vp.Width, vp.Height));
        }
    }

    private void SetViewport(Rectangle vp)
    {
        impl.Viewport = vp;
    }

    public Vector2 PolygonOffset
    {
        get => impl.PolygonOffset;
        set => impl.PolygonOffset = value;
    }

    public void ClearAll()
    {
        impl.ClearAll(ClearColor);
        frameNumber++;
    }

    public void ClearColorOnly()
    {
        impl.ClearColorOnly(ClearColor);
    }

    public void ClearDepth()
    {
        impl.ClearDepth();
    }

    private bool viewportErrorTriggered;

    internal void BeginFrame()
    {
        impl.BeginFrame();
    }

    internal void EndFrame()
    {
        if (viewports.Count != 1)
        {
            if (!viewportErrorTriggered)
            {
                FLLog.Error("Render", "Internal Error: viewports.Count != 1 at end of frame (single trigger)");
                viewportErrorTriggered = true;
            }
#if DEBUG
                throw new Exception ("viewports.Count != 1 at end of frame");
#else
            viewports = new Stack<Rectangle>([viewports.Peek()]);
#endif
        }
    }

    public void DrawNoVertexBuffer(PrimitiveTypes types, int primitiveCount)
    {
        impl.DrawNoVertexBuffer(types, primitiveCount);
    }

    public void TintViewport(Color4 color)
    {
        tintShader.SetUniformBlock(3, ref color);
        // Save state
        var bm = impl.BlendMode;
        var cull = impl.CullEnabled;
        var depth = impl.DepthEnabled;
        var sh = impl.Shader;
        // Tint
        impl.BlendMode = Graphics.BlendMode.Normal;
        impl.CullEnabled = false;
        impl.DepthEnabled = false;
        impl.Shader = tintShader.Backing;
        impl.DrawNoVertexBuffer(PrimitiveTypes.TriangleList, 1);
        // Restore state
        impl.BlendMode = bm;
        impl.CullEnabled = cull;
        impl.DepthEnabled = depth;
        impl.Shader = sh;
    }
}
