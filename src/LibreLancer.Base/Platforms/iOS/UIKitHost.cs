// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

#if __IOS__
using System;
using CoreGraphics;
using Foundation;
using UIKit;

namespace LibreLancer.Platforms;

/// <summary>
/// Main-thread owned UIKit objects shared with the game thread. CreateWindow() must be called
/// from AppDelegate.FinishedLaunching before the game thread is started.
/// </summary>
public static class UIKitHost
{
    internal static UIWindow? Window;
    internal static GameView? View;
    internal static UIKitOverlay? Overlay;
    /// <summary>Set by the app delegate while the app is in the background (game thread pauses).</summary>
    public static volatile bool Suspended;
    /// <summary>Enabled by launching with librelancer://autotest; starts a new game and logs FPS.</summary>
    public static bool AutoTest;
    /// <summary>Also enabled when the URL contains "autoshots"; captures a screenshot every 5 seconds.</summary>
    public static bool AutoShots;
    /// <summary>Enabled when the URL contains "profile"; turns on fine-grained per-draw timing (slow).</summary>
    public static bool AutoProfile;

    /// <summary>The key window (for presenting alerts from the game thread).</summary>
    public static UIWindow? KeyWindow => Window;

    public static void CreateWindow()
    {
        var bounds = UIScreen.MainScreen.Bounds;
        Window = new UIWindow(bounds);
        var controller = new GameViewController();
        View = new GameView(bounds)
        {
            AutoresizingMask = UIViewAutoresizing.FlexibleWidth | UIViewAutoresizing.FlexibleHeight
        };
        controller.View = View;
        Window.RootViewController = controller;
        Window.MakeKeyAndVisible();
        // Gameplay shouldn't be interrupted by the auto-lock timer
        UIApplication.SharedApplication.IdleTimerDisabled = true;
        Overlay = new UIKitOverlay(View);
    }
}

[Register("LLGameViewController")]
internal class GameViewController : UIViewController
{
    public override bool PrefersStatusBarHidden() => true;

    public override bool PrefersHomeIndicatorAutoHidden => true;

    public override UIInterfaceOrientationMask GetSupportedInterfaceOrientations() =>
        UIInterfaceOrientationMask.Landscape;

    public override UIInterfaceOrientation PreferredInterfaceOrientationForPresentation() =>
        UIInterfaceOrientation.LandscapeLeft;

    public override bool ShouldAutorotate() => false;
}
#endif
