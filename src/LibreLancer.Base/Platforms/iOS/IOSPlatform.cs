// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

#if __IOS__
using System;
using System.IO;
using Foundation;
using UIKit;

namespace LibreLancer.Platforms;

/// <summary>
/// Platform services for iOS: sandbox paths, system font lookup and a no-op mount watcher
/// (iOS apps are sandboxed and cannot see a filesystem mount table).
/// </summary>
internal class IOSPlatform : IPlatform
{
    private bool? caseSensitive;

    public void Init(string sdlBackend)
    {
    }

    public static string HomeDirectory =>
        Environment.GetEnvironmentVariable("HOME") ?? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    public static string DocumentsDirectory => Path.Combine(HomeDirectory, "Documents");

    public static string LibraryDirectory => Path.Combine(HomeDirectory, "Library");

    public string GetLocalConfigFolder()
    {
        var dir = Path.Combine(LibraryDirectory, "Application Support", "Librelancer");
        try
        {
            Directory.CreateDirectory(dir);
        }
        catch
        {
            dir = Path.Combine(DocumentsDirectory, "Librelancer");
            Directory.CreateDirectory(dir);
        }
        return dir;
    }

    public bool IsDirCaseSensitive(string directory)
    {
        if (caseSensitive.HasValue)
            return caseSensitive.Value;
        // iOS uses APFS, case-insensitive by default. Probe the (writable) config folder.
        var probeDir = GetLocalConfigFolder();
        var lower = Path.Combine(probeDir, "caseprobe.tmp");
        var upper = Path.Combine(probeDir, "CASEPROBE.TMP");
        try
        {
            File.WriteAllText(lower, "x");
            caseSensitive = !File.Exists(upper);
            File.Delete(lower);
        }
        catch
        {
            caseSensitive = false;
        }
        return caseSensitive.Value;
    }

    private static readonly string[] MonospaceCandidates =
    {
        "/System/Library/Fonts/Core/Courier.ttc",
        "/System/Library/Fonts/Courier.ttc",
        "/System/Library/Fonts/Core/Menlo.ttc",
        "/System/Library/Fonts/Core/Helvetica.ttc",
    };

    public byte[]? GetMonospaceBytes()
    {
        foreach (var f in MonospaceCandidates)
        {
            if (File.Exists(f))
                return File.ReadAllBytes(f);
        }
        return null;
    }

    public PlatformEvents SubscribeEvents(IUIThread mainThread) => new IOSPlatformEvents();

    public MountInfo[] GetMounts() => [];

    public void Shutdown()
    {
    }

    private sealed class IOSPlatformEvents : PlatformEvents
    {
        public override void Dispose()
        {
        }
    }
}
#endif
