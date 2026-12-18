using System;
using System.IO;
using System.Threading;
using Foundation;
using UIKit;
using LibreLancer;
using LibreLancer.Platforms;

namespace lancer.ios;

[Register("AppDelegate")]
public class AppDelegate : UIApplicationDelegate
{
    private static FreelancerGame? game;

    public override bool FinishedLaunching(UIApplication application, NSDictionary? launchOptions)
    {
        // Window + CAEAGLLayer view must be created on the main thread before the game thread starts
        UIKitHost.CreateWindow();
        var thread = new Thread(GameThread)
        {
            IsBackground = true,
            Name = "LibreLancer Game"
        };
        thread.Start();
        return true;
    }

    [Export("application:openURL:options:")]
    public bool OpenUrl(UIApplication app, NSUrl url, NSDictionary options)
    {
        var urlString = url.AbsoluteString;
        if (urlString.Contains("autotest", StringComparison.OrdinalIgnoreCase))
        {
            UIKitHost.AutoTest = true;
            UIKitHost.AutoShots = urlString.Contains("autoshots", StringComparison.OrdinalIgnoreCase);
            UIKitHost.AutoProfile = urlString.Contains("profile", StringComparison.OrdinalIgnoreCase);
            FLLog.Info("iOS", "AutoTest mode enabled" + (UIKitHost.AutoShots ? " (screenshots)" : " (no screenshots)") + (UIKitHost.AutoProfile ? " (detailed profile)" : ""));
        }
        return true;
    }

    public override void DidEnterBackground(UIApplication application) => UIKitHost.Suspended = true;
    public override void WillEnterForeground(UIApplication application) => UIKitHost.Suspended = false;
    public override void WillTerminate(UIApplication application) => UIKitHost.Suspended = true;

    private static string Home => Environment.GetEnvironmentVariable("HOME") ?? ".";

    private static void GameThread()
    {
        try
        {
            var configDir = Path.Combine(Home, "Library", "Application Support", "Librelancer");
            Directory.CreateDirectory(configDir);
            FLLog.CreateSpewFile(Path.Combine(configDir, "librelancer.log"));
            FLLog.Info("iOS", $"LibreLancer iOS starting on {UIDevice.CurrentDevice.Model} (iOS {UIDevice.CurrentDevice.SystemVersion})");
            FLLog.Info("iOS", $"Documents: {Path.Combine(Home, "Documents")}");

            var cfgPath = Path.Combine(configDir, "librelancer.ini");
            var cfg = GameConfig.Create(true, () => cfgPath);

            if (!GameConfig.CheckFLDirectory(cfg.FreelancerPath))
            {
                var found = FindFreelancerDir();
                if (found != null)
                {
                    cfg.FreelancerPath = found;
                    cfg.Save();
                }
            }

            if (!GameConfig.CheckFLDirectory(cfg.FreelancerPath))
            {
                FLLog.Error("iOS", "Freelancer data not found in Documents/Freelancer");
                ShowAlert("Freelancer data not found",
                    "Copy your Freelancer installation into the app's Documents folder.\n\n" +
                    "Use the Files app (On My iPad > Librelancer > Documents) or Finder/iTunes File Sharing " +
                    "and put the game files in Documents/Freelancer so that Documents/Freelancer/EXE/freelancer.ini exists.\n\n" +
                    "Then restart Librelancer.");
                return;
            }

            FLLog.Info("iOS", $"Using Freelancer data at {cfg.FreelancerPath}");
            game = new FreelancerGame(cfg);
            game.Run();
            FLLog.Info("iOS", "Game exited");
        }
        catch (Exception ex)
        {
            WriteFatal("fatal.txt", ex);
            FLLog.Error("iOS", "Fatal: " + ex);
            ShowAlert("Librelancer crashed", ex.GetType().Name + ": " + ex.Message);
        }
    }

    internal static void WriteFatal(string fileName, object ex)
    {
        try
        {
            var dir = Path.Combine(Home, "Library", "Application Support", "Librelancer");
            Directory.CreateDirectory(dir);
            File.AppendAllText(Path.Combine(dir, fileName),
                $"[{DateTime.Now:HH:mm:ss}] {ex}\n");
            Console.Error.WriteLine("[LibreLancer fatal] " + ex);
            Console.Error.Flush();
        }
        catch
        {
            // best effort
        }
    }

    private static string? FindFreelancerDir()
    {
        var docs = Path.Combine(Home, "Documents");
        string[] candidates =
        {
            Path.Combine(docs, "Freelancer"),
            Path.Combine(docs, "freelancer"),
            Path.Combine(docs, "FL"),
            docs,
        };
        foreach (var c in candidates)
        {
            if (Directory.Exists(c) && GameConfig.CheckFLDirectory(c))
                return c;
        }
        if (Directory.Exists(docs))
        {
            try
            {
                foreach (var d in Directory.GetDirectories(docs))
                {
                    if (GameConfig.CheckFLDirectory(d))
                        return d;
                }
            }
            catch
            {
                // ignored
            }
        }
        return null;
    }

    private static void ShowAlert(string title, string message)
    {
        UIApplication.SharedApplication.BeginInvokeOnMainThread(() =>
        {
            var alert = UIAlertController.Create(title, message, UIAlertControllerStyle.Alert);
            alert.AddAction(UIAlertAction.Create("OK", UIAlertActionStyle.Default, null));
            UIKitHost.KeyWindow?.RootViewController?.PresentViewController(alert, true, null);
        });
    }
}

public static class Program
{
    private static void Main(string[] args)
    {
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            AppDelegate.WriteFatal("unhandled.txt", e.ExceptionObject + (e.IsTerminating ? " (terminating)" : ""));
        UIApplication.Main(args, null, typeof(AppDelegate));
    }
}
