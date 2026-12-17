using System;
using System.Numerics;
using LibreLancer.Graphics.Vertices;
using LibreLancer.ImageLib;

namespace LibreLancer.Graphics.Backends.Null;

internal class NullRenderContext : IRenderContext
{
    public AntialiasMode MaxAntialias => AntialiasMode.SMAAUltra;
    public int MaxAnisotropy => 0;
    public int AnisotropyLevel { get; set; }
    public bool SupportsWireframe => false;


    public NullRenderContext()
    {
    }

    public void SetIdentityCamera()
    {
    }

    public void SetCamera(ICamera camera)
    {
    }

    public void BeginFrame()
    {
    }

    public void ClearAll(Color4 clearColor)
    {
    }

    public void ClearColorOnly(Color4 clearColor)
    {
    }

    public void ClearDepth()
    {
    }

    public void ApplyShader(IShader? shader)
    {
    }

    public bool ScissorEnabled { get; set; }

    public IRenderTarget? RenderTarget { get; set; }

    public IShader? Shader { get; set; }

    public IShader CreateShader(ReadOnlySpan<byte> program) =>
        new NullShader();

    public IElementBuffer CreateElementBuffer(int count, bool isDynamic = false) =>
        new NullElementBuffer(count);

    public IVertexBuffer CreateVertexBuffer(IVertexType type, int length, bool isStream = false) =>
        new NullVertexBuffer(type, length, isStream);

    public IInstanceBuffer CreateInstanceBuffer(IVertexBuffer parent, IVertexType type, int length) =>
        new NullVertexBuffer(type, length, true);

    public ITexture2D CreateTexture2D(int width, int height, int levelCount, SurfaceFormat format) =>
        new NullTexture2D(width, height, format, levelCount);

    public ITextureCube CreateTextureCube(int size, int levelCount, SurfaceFormat format) =>
        new NullTextureCube(size, format, 1, 256 * 256 * 6);

    public IDepthBuffer CreateDepthBuffer(int width, int height, bool stencil) =>
        new NullDepthBuffer();

    public ITexture2D CreateTextureForRenderTarget(int width, int height, int levelCount, SurfaceFormat format)
        => new NullTexture2D(width, height, format, levelCount);

    public IRenderTarget2D CreateRenderTarget2D(ITexture2D texture, IDepthBuffer? buffer) =>
        new NullRenderTarget2D(texture.Width, texture.Height);

    public IMultisampleTarget CreateMultisampleTarget(int width, int height, int samples) =>
        new NullMultisampleTarget(width, height);

    public IStorageBuffer CreateStorageBuffer(int size, int stride) =>
        new NullStorageBuffer(size, stride);

    public ushort BlendMode { get; set; }
    public bool DepthEnabled { get; set; }
    public bool CullEnabled { get; set; }
    public bool StencilEnabled { get; set; }
    public bool ColorWrite { get; set; }
    public bool DepthWrite { get; set; }
    public Vector2 DepthRange { get; set; }
    public Vector2 PolygonOffset { get; set; }
    public StencilTest Stencil { get; set; }
    public int StencilReference { get; set; }
    public DepthFunction DepthFunction { get; set; }
    public CullFaces CullFaces { get; set; }
    public bool Wireframe { get; set; }

    public Rectangle ScissorRect { get; set; }

    public Rectangle Viewport { get; set; }

    public bool HasFeature(GraphicsFeature feature) => false;

    public string GetRenderer() => "NULL";

    public void MakeCurrent(IntPtr sdlWindow)
    {
    }

    public unsafe void SwapWindow(IntPtr sdlWindow, bool vsync, bool fullscreen)
    {
        if (SDL3.Supported)
        {
            SDL3.SDL_Surface* window_surface = (SDL3.SDL_Surface*)SDL3.SDL_GetWindowSurface(sdlWindow);
            var r = new SDL3.SDL_Rect();
            r.x = 0;
            r.y = 0;
            r.w = window_surface->w;
            r.h = window_surface->h;
            SDL3.SDL_FillSurfaceRect((IntPtr)window_surface, (IntPtr)(&r), 0xFFFF0000);
            SDL3.SDL_UpdateWindowSurface(sdlWindow);
        }
        else
        {
            SDL2.SDL_Surface* window_surface = (SDL2.SDL_Surface*)SDL2.SDL_GetWindowSurface(sdlWindow);
            var r = new SDL2.SDL_Rect();
            r.x = 0;
            r.y = 0;
            r.w = window_surface->w;
            r.h = window_surface->h;
            SDL2.SDL_FillRect((IntPtr)window_surface, ref r, 0xFFFF0000);
            SDL2.SDL_UpdateWindowSurface(sdlWindow);
        }

    }

    public Image SwapAndTakeScreenshot(IntPtr sdlWindow, bool vsync, bool fullscreen) => new();

    public Point GetDrawableSize(IntPtr sdlWindow)
    {
        if (SDL3.Supported)
        {
            SDL3.SDL_GetWindowSize(sdlWindow, out int windowWidth, out int windowHeight);
            return new Point(windowWidth, windowHeight);
        }
        else
        {
            SDL2.SDL_GetWindowSize(sdlWindow, out int windowWidth, out int windowHeight);
            return new Point(windowWidth, windowHeight);
        }
    }

    public void QueryFences()
    {
    }

    public void SetTextureSlot(int slot, Texture? texture)
    {
    }

    public void SetSamplerState(int slot, SamplerState state)
    {
    }

    public void SetVertexTextureSlot(int slot, Texture? texture)
    {
    }

    public void SetVertexSamplerState(int slot, SamplerState state)
    {
    }

    public void DrawNoVertexBuffer(PrimitiveTypes type, int primitiveCount)
    {
    }

    public void EnablePipelineCaching(string cachePath)
    {
    }

    public void Dispose()
    {
    }
}
