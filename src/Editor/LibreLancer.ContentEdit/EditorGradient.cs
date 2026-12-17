using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using LibreLancer.Graphics;

namespace LibreLancer.ContentEdit;

/// <summary>
/// A stop for a gradient
/// </summary>
/// <param name="position">0-1 float representing the Y position of this stop</param>
/// <param name="color">The color of the stop</param>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct EditorGradientStop(float position, Color3f color)
{
    /// <summary>
    /// 0-1 float representing the Y position of this stop
    /// </summary>
    public float Position = position;
    /// <summary>
    /// The color of the stop
    /// </summary>
    public Color3f Color = color;
}

/// <summary>
/// A vertical linear gradient with multiple stops that may be drawn to the screen, and serialized
/// </summary>
public class EditorGradient
{
    /// <summary>
    /// The gradient stops
    /// </summary>
    public RefList<EditorGradientStop> Stops = new();

    /// <summary>
    /// Deserializes a gradient from a modified base64 string
    /// </summary>
    /// <param name="str">The string to deserialize</param>
    /// <param name="gradient">The parsed gradient</param>
    /// <returns>True if parse was successful, false otherwise</returns>
    public static bool TryDeserialize(string str, [NotNullWhen(true)] out EditorGradient? gradient)
    {
        Span<byte> buffer = stackalloc byte[512];
        gradient = new() { Stops = [default] };
        if (Convert.TryFromBase64String(str.Replace('_', '='), buffer, out int len) &&
            len >= 4)
        {
            var stopCount = Unsafe.ReadUnaligned<int>(ref buffer[0]);
            var start = 4;
            if (start + (16 * stopCount) > len)
                return false;
            gradient = new EditorGradient();
            for (int i = 0; i < stopCount; i++)
            {
                gradient.Stops.Add(Unsafe.ReadUnaligned<EditorGradientStop>(ref buffer[4 + 16 * i]));
            }
            if(stopCount == 0)
                gradient.Stops.Add(default);

            return true;
        }

        return false;
    }

    /// <summary>
    /// Serializes this gradient to a modified base64 string
    /// </summary>
    /// <returns>A string representing the contents of the gradient</returns>
    public string Serialize()
    {
        var bytes = new byte[4 + Stops.Count * 16];
        Unsafe.WriteUnaligned(ref bytes[0], Stops.Count);
        for (int i = 0; i < Stops.Count; i++)
        {
            Unsafe.WriteUnaligned(ref bytes[4 + 16 * i], Stops[i]);
        }

        return Convert.ToBase64String(bytes).Replace('=', '_');
    }

    /// <summary>
    /// Creates a copy of this EditorGradient
    /// </summary>
    /// <returns>A copy of this EditorGradient</returns>
    public EditorGradient MakeCopy()
    {
        var g = new EditorGradient();
        foreach(var s in Stops)
            g.Stops.Add(s);
        return g;
    }

    /// <summary>
    /// Renders this EditorGradient to the currently bound target
    /// </summary>
    /// <param name="context">The RenderContext to render to</param>
    /// <param name="rectangle">The bounds of the gradient</param>
    public void Render(RenderContext context, Rectangle rectangle)
    {
        if (Stops.Count == 0)
            return;
        var dl = context.Renderer2D.CreateDrawList();

        dl.FillRectangle(rectangle, new(Stops[^1].Color, 1f));
        if (Stops[0].Position > 0)
        {
            var h = (Stops[0].Position) * rectangle.Height;
            dl.FillRectangle(new RectangleF(rectangle.X, rectangle.Y, rectangle.Width, h), new(Stops[0].Color, 1));
        }

        for (int i = 0; i < Stops.Count - 1; i++)
        {
            var sTop = Stops[i];
            var sBtm = Stops[i + 1];
            var y1 = rectangle.Y + (rectangle.Height * sTop.Position);
            var y2 = rectangle.Y + (rectangle.Height * sBtm.Position);
            dl.DrawVerticalGradient(new RectangleF(rectangle.X, y1, rectangle.Width, y2 - y1), new(sTop.Color,1), new(sBtm.Color, 1));
        }

        dl.Render();
    }
}
