using System;
using System.Numerics;
using System.Runtime.InteropServices;

namespace LibreLancer.Graphics.Backends.SDLGPU;

struct RenderPassData
{
    public struct CmdUniformSlot
    {
        public IntPtr Data;
        public int DataSize;
    }

    [System.Runtime.CompilerServices.InlineArray(16)]
    public struct UniformsArray
    {
        public CmdUniformSlot _0;
    }

    [System.Runtime.CompilerServices.InlineArray(8)]
    public struct SamplerBindingArray
    {
        public SDL3.SDL_GPUTextureSamplerBinding _0;
    }

    [System.Runtime.CompilerServices.InlineArray(8)]
    public struct StorageBindingArray
    {
        public IntPtr _0;
    }

    public static Span<SDL3.SDL_GPUTextureSamplerBinding> GetCurrentVertexSamplers(
        ref RenderPassData data)
    {
        return ((Span<SDL3.SDL_GPUTextureSamplerBinding>)data.VertexSamplers).Slice(0, data.BoundVertSamplerCount);
    }

    public static Span<SDL3.SDL_GPUTextureSamplerBinding> GetCurrentFragmentSamplers(
        ref RenderPassData data)
    {
        return ((Span<SDL3.SDL_GPUTextureSamplerBinding>)data.FragmentSamplers).Slice(0, data.BoundFragSamplerCount);
    }

    public static bool SamplersNeedUpdate(Span<SDL3.SDL_GPUTextureSamplerBinding> existing,
        Span<SDL3.SDL_GPUTextureSamplerBinding> newer)
    {
        if (newer.Length > existing.Length)
            return true;
        var a = MemoryMarshal.Cast<SDL3.SDL_GPUTextureSamplerBinding, byte>(newer);
        var b = MemoryMarshal.Cast<SDL3.SDL_GPUTextureSamplerBinding, byte>(existing.Slice(0, newer.Length));
        return !a.SequenceEqual(b);
    }

    public void SetCurrentVertexSamplers(Span<SDL3.SDL_GPUTextureSamplerBinding> src)
    {
        src.CopyTo(VertexSamplers);
        BoundVertSamplerCount = src.Length;
    }

    public void SetCurrentFragmentSamplers(Span<SDL3.SDL_GPUTextureSamplerBinding> src)
    {
        src.CopyTo(FragmentSamplers);
        BoundFragSamplerCount = src.Length;
    }

    public static Span<IntPtr> GetCurrentVertexStorage(
        ref RenderPassData data)
    {
        return ((Span<IntPtr>)data.VertexStorage).Slice(0, data.BoundVertStorageCount);
    }

    public static Span<IntPtr> GetCurrentFragmentStorage(
        ref RenderPassData data)
    {
        return ((Span<IntPtr>)data.FragmentStorage).Slice(0, data.BoundFragStorageCount);
    }

    public static bool StorageNeedUpdate(Span<IntPtr> existing,
        Span<IntPtr> newer)
    {
        if (newer.Length > existing.Length)
            return true;
        var a = MemoryMarshal.Cast<IntPtr, byte>(newer);
        var b = MemoryMarshal.Cast<IntPtr, byte>(existing.Slice(0, newer.Length));
        return !a.SequenceEqual(b);
    }

    public void SetCurrentVertexStorage(Span<IntPtr> src)
    {
        src.CopyTo(VertexStorage);
        BoundVertStorageCount = src.Length;
    }

    public void SetCurrentFragmentStorage(Span<IntPtr> src)
    {
        src.CopyTo(FragmentStorage);
        BoundFragStorageCount = src.Length;
    }


    public UniformsArray VertexSlots;
    public UniformsArray FragmentSlots;
    public SamplerBindingArray VertexSamplers;
    public SamplerBindingArray FragmentSamplers;
    public StorageBindingArray VertexStorage;
    public StorageBindingArray FragmentStorage;
    public int BoundVertSamplerCount;
    public int BoundFragSamplerCount;
    public int BoundVertStorageCount;
    public int BoundFragStorageCount;
    public IntPtr CurrentGraphicsPipeline;
    public int CurrentStencilReference;
    public bool NeedFragmentSamplerBind;
    public bool NeedVertexSamplerBind;
    public bool NeedVertexBufferBind;
    public VertexBufferBinding VertexBinding;
    public IntPtr ElementBuffer;
    public Rectangle Viewport;
    public Vector2 DepthRange;
    public Rectangle Scissor;

    public static RenderPassData WithPipeline(IntPtr pipeline) => new()
    {
        CurrentGraphicsPipeline = pipeline,
        NeedVertexSamplerBind = true,
        NeedFragmentSamplerBind = true,
        NeedVertexBufferBind = true,
    };

    public static RenderPassData WithPipelineAndViewport(
        IntPtr pipeline,
        Rectangle viewport,
        Vector2 depthRange,
        Rectangle scissor) => WithPipeline(pipeline) with
    {
        Viewport = viewport, DepthRange = depthRange, Scissor = scissor
    };
}
