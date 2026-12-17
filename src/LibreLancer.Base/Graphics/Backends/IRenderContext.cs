using System;
using System.Numerics;
using LibreLancer.Graphics.Vertices;
using LibreLancer.ImageLib;

namespace LibreLancer.Graphics.Backends;

internal interface IRenderContext : IDisposable
{
    AntialiasMode MaxAntialias { get; }
    int MaxAnisotropy { get; }
    int AnisotropyLevel { get; set; }
    bool SupportsWireframe { get; }

    void BeginFrame();

    void ClearAll(Color4 clearColor);
    void ClearColorOnly(Color4 clearColor);
    void ClearDepth();

    IShader CreateShader(ReadOnlySpan<byte> program);

    IElementBuffer CreateElementBuffer(int count, bool isDynamic = false);
    IVertexBuffer CreateVertexBuffer(IVertexType type, int length, bool isStream = false);

    IInstanceBuffer CreateInstanceBuffer(IVertexBuffer parent, IVertexType type, int length);

    ITexture2D CreateTexture2D(int width, int height, int levelCount, SurfaceFormat format);

    ITextureCube CreateTextureCube(int size, int levelCount, SurfaceFormat format);

    IDepthBuffer CreateDepthBuffer(int width, int height, bool stencil);

    ITexture2D CreateTextureForRenderTarget(int width, int height, int levelCount, SurfaceFormat format);

    IRenderTarget2D CreateRenderTarget2D(ITexture2D texture, IDepthBuffer? buffer);

    IMultisampleTarget CreateMultisampleTarget(int width, int height, int samples);

    IStorageBuffer CreateStorageBuffer(int size, int stride);

    ushort BlendMode { get; set; }

    bool DepthEnabled { get; set; }

    bool CullEnabled { get; set; }

    bool StencilEnabled { get; set; }

    bool ColorWrite { get; set; }

    bool DepthWrite { get; set; }

    Vector2 DepthRange { get; set; }

    Vector2 PolygonOffset { get; set; }

    StencilTest Stencil { get; set; }

    int StencilReference { get; set; }

    DepthFunction DepthFunction { get; set; }

    CullFaces CullFaces { get; set; }

    bool Wireframe { get; set; }

    Rectangle ScissorRect { get; set; }

    Rectangle Viewport { get; set; }

    bool ScissorEnabled { get; set; }

    IRenderTarget? RenderTarget { get; set; }

    IShader? Shader { get; set; }

    void SetCamera(ICamera camera);
    void SetIdentityCamera();

    bool HasFeature(GraphicsFeature feature);

    string GetRenderer();

    void MakeCurrent(IntPtr sdlWindow);
    void SwapWindow(IntPtr sdlWindow, bool vsync, bool fullscreen);

    Image SwapAndTakeScreenshot(IntPtr sdlWindow, bool vsync, bool fullscreen);

    Point GetDrawableSize(IntPtr sdlWindow);

    void QueryFences();

    void SetTextureSlot(int slot, Texture? texture);
    void SetSamplerState(int slot, SamplerState state);
    void SetVertexTextureSlot(int slot, Texture? texture);
    void SetVertexSamplerState(int slot, SamplerState state);
    void DrawNoVertexBuffer(PrimitiveTypes type, int primitiveCount);

    void EnablePipelineCaching(string cachePath);
}
