using System;
using System.Runtime.InteropServices;

namespace LibreLancer.Graphics;

public struct StencilTest : IEquatable<StencilTest>
{
    private uint Packed;

    public static readonly StencilTest Default = new(
        StencilFunction.Always,
        StencilOperation.Keep,
        StencilOperation.Keep,
        StencilOperation.Keep,
        0xFF
    );

    // Bits 0-2
    public StencilFunction Function
    {
        readonly get => (StencilFunction)(Packed & 0x7);
        set => Packed = (Packed & ~0x7u) | ((uint)value & 0x7);
    }

    // Bits 3-5
    public StencilOperation Fail
    {
        readonly get => (StencilOperation)((Packed >> 3) & 0x7);
        set => Packed = (Packed & ~(0x7u << 3)) | (((uint)value & 0x7) << 3);
    }

    // Bits 6-8
    public StencilOperation DepthFail
    {
        readonly get => (StencilOperation)((Packed >> 6) & 0x7);
        set => Packed = (Packed & ~(0x7u << 6)) | (((uint)value & 0x7) << 6);
    }

    // Bits 9-11
    public StencilOperation Pass
    {
        readonly get => (StencilOperation)((Packed >> 9) & 0x7);
        set => Packed = (Packed & ~(0x7u << 9)) | (((uint)value & 0x7) << 9);
    }

    // Bits 12-19
    public byte Mask
    {
        readonly get => (byte)((Packed >> 12) & 0xFF);
        set => Packed = (Packed & ~(0xFFu << 12)) | ((uint)value << 12);
    }

    public StencilTest(
        StencilFunction function,
        StencilOperation fail,
        StencilOperation depthFail,
        StencilOperation pass,
        byte mask)
    {
        Packed = 0;
        Function = function;
        Fail = fail;
        DepthFail = depthFail;
        Pass = pass;
        Mask = mask;
    }

    public readonly bool Equals(StencilTest other) => Packed == other.Packed;

    public override readonly bool Equals(object? obj) =>
        obj is StencilTest other && Equals(other);

    public override readonly int GetHashCode() => (int)Packed;

    public static bool operator ==(StencilTest left, StencilTest right) =>
        left.Equals(right);

    public static bool operator !=(StencilTest left, StencilTest right) =>
        !left.Equals(right);
}
