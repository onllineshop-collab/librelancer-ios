using System;
using System.Diagnostics;
using System.Text;

namespace LibreLancer;

public enum ProfSlot
{
    GameClear,
    GameStateDraw,
    GameTypewriter,
    WorldRenderUpdate,
    SysPrepare,
    SysClear,
    SysPreDraw,
    SysOpaque,
    SysOpaqueFlush,
    SysStarsphere,
    SysTransparent,
    SysDebug,
    SysOther,
    SpaceUIUpdate,
    SpaceTimeUpdate,
    SpaceTimeFixed,
    SpaceWorldClient,
    SpaceTimeInterp,
    SpaceOtherUpdate,
    SpaceSysDraw,
    SpaceUI,
    RoomScene,
    RoomUIWidget,
    RoomUI,
    VboBase,
    VboApply,
    VboDrawCall,
    ApplyState,
    ApplyTextures,
    ApplyVertexTex,
    ApplyShaderCall,
    ApplyCameraUpload,
    ApplyShaderUse,
    ApplyStorage,
    ShaderUseSetup,
    ShaderBlockCpu,
    ShaderBlockUpload,
    ShaderSamplers,
    MatUseCmd,
    MatUseImmediate,
    MatSetWorld,
    MatBindTex,
    MatSetLights,
    Count
}

/// <summary>
/// Lightweight opt-in frame phase profiler (enabled only in AutoTest builds/runs).
/// Call Mark(slot, ref mark) to attribute time since the previous mark to a slot.
/// </summary>
public static class FrameProfiler
{
    public static bool Enabled;
    public static bool Detailed;
    private static readonly double[] values = new double[(int)ProfSlot.Count];
    private static readonly int[] counts = new int[(int)ProfSlot.Count];
    private static int drawCalls;
    private static readonly double msPerTick = 1000.0 / Stopwatch.Frequency;

    public static long Begin() => Enabled ? Stopwatch.GetTimestamp() : 0;

    public static long BeginDetail() => Detailed ? Stopwatch.GetTimestamp() : 0;

    public static void Mark(ProfSlot slot, ref long mark)
    {
        if (!Enabled || mark == 0)
            return;
        var now = Stopwatch.GetTimestamp();
        values[(int)slot] += (now - mark) * msPerTick;
        counts[(int)slot]++;
        mark = now;
    }

    public static void MarkDetail(ProfSlot slot, ref long mark)
    {
        if (!Detailed || mark == 0)
            return;
        var now = Stopwatch.GetTimestamp();
        values[(int)slot] += (now - mark) * msPerTick;
        counts[(int)slot]++;
        mark = now;
    }

    public static void AddDrawCall()
    {
        if (Enabled) drawCalls++;
    }

    public static string ReportAndReset(int frames)
    {
        if (!Enabled)
            return "";
        if (frames < 1) frames = 1;
        var sb = new StringBuilder();
        sb.Append("dc=").Append(drawCalls / frames);
        for (int i = 0; i < (int)ProfSlot.Count; i++)
        {
            if (counts[i] == 0) continue;
            if (sb.Length > 0) sb.Append(' ');
            sb.Append((ProfSlot)i).Append('=').Append((values[i] / frames).ToString("F1"));
        }
        Array.Clear(values);
        Array.Clear(counts);
        drawCalls = 0;
        return sb.ToString();
    }
}
