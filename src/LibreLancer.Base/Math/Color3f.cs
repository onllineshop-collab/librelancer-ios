// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace LibreLancer;

public struct Color3f : IEquatable<Color3f>
{
    public bool Equals(Color3f other)
    {
        return R.Equals(other.R) && G.Equals(other.G) && B.Equals(other.B);
    }

    public override bool Equals(object? obj)
    {
        return obj is Color3f other && Equals(other);
    }

    public static bool operator ==(Color3f left, Color3f right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Color3f left, Color3f right)
    {
        return !left.Equals(right);
    }

    public static readonly Color3f White = new Color3f(1, 1, 1);
    public static readonly Color3f Black = new Color3f(0, 0, 0);

    public float R;
    public float G;
    public float B;

    public Color3f(float r, float g, float b)
    {
        R = r;
        G = g;
        B = b;
    }

    public Color3f(Vector3 val) : this(val.X, val.Y, val.Z) {}
    public Color4 ToColor4() => new Color4(R, G, B, 1.0f);

    public override string ToString ()
    {
        return $"[R:{R}, G:{G}, B:{B}]";
    }

    public static implicit operator Vector3(Color3f c) => Unsafe.BitCast<Color3f, Vector3>(c);
    public static implicit operator Color3f(Vector3 v) => Unsafe.BitCast<Vector3, Color3f>(v);

    public static Color3f operator *(Color3f a, Color3f b) => (Vector3)a * (Vector3)b;

    public static Color3f operator *(Color3f a, float b) => (Vector3)a * b;

    public static Color3f operator +(Color3f a, Color3f b) => (Vector3)a + (Vector3)b;

    public static Color3f operator -(Color3f a, Color3f b) => (Vector3)a - (Vector3)b;

    public static Color3f Clamp(Color3f n, Color3f min, Color3f max) => MathHelper.Clamp(n, min, max);



    public override int GetHashCode()
    {
        return HashCode.Combine(R, G, B);
    }
}
