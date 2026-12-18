// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

#if __IOS__
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using CoreAnimation;
using CoreGraphics;
using Foundation;
using LibreLancer.Graphics;
using LibreLancer.Graphics.Backends;
using LibreLancer.Graphics.Backends.OpenGL;
using OpenGLES;
using UIKit;

namespace LibreLancer.Platforms;

/// <summary>
/// Game window/host for iOS: an EAGL (OpenGL ES 3.0) drawable on a background game thread,
/// with touches translated to the Mouse/Keyboard model used by LibreLancer.
/// </summary>
internal sealed class UIKitGame : IGame
{
    // Drawable pixels per point. 1.0 renders at 1024x768 on a 1024x768pt iPad (mini 2/3/4),
    // which is the sweet spot for the A7 GPU and 1GB of RAM. Raise to 1.5/2.0 for sharper output.
    internal const float RenderScale = 1.0f;

    private const int GL_RENDERBUFFER = 0x8D41;
    private const int GL_FRAMEBUFFER = 0x8D40;
    private const int GL_COLOR_ATTACHMENT0 = 0x8CE0;
    private const int GL_DEPTH_ATTACHMENT = 0x8D00;
    private const int GL_STENCIL_ATTACHMENT = 0x8D20;
    private const int GL_DEPTH24_STENCIL8_OES = 0x88F0;
    private const int GL_RENDERBUFFER_WIDTH = 0x8D42;
    private const int GL_RENDERBUFFER_HEIGHT = 0x8D43;
    private const int GL_FRAMEBUFFER_COMPLETE = 0x8CD5;
    private const string GL_LIBRARY = "/System/Library/Frameworks/OpenGLES.framework/OpenGLES";

    [DllImport(GL_LIBRARY)] private static extern void glGenRenderbuffers(int n, out uint renderbuffers);
    [DllImport(GL_LIBRARY)] private static extern void glDeleteRenderbuffers(int n, ref uint renderbuffers);
    [DllImport(GL_LIBRARY)] private static extern void glBindRenderbuffer(int target, uint renderbuffer);
    [DllImport(GL_LIBRARY)] private static extern void glRenderbufferStorage(int target, int internalformat, int width, int height);
    [DllImport(GL_LIBRARY)] private static extern void glGetRenderbufferParameteriv(int target, int pname, out int param);
    [DllImport(GL_LIBRARY)] private static extern void glGenFramebuffers(int n, out uint framebuffers);
    [DllImport(GL_LIBRARY)] private static extern void glDeleteFramebuffers(int n, ref uint framebuffers);
    [DllImport(GL_LIBRARY)] private static extern void glBindFramebuffer(int target, uint framebuffer);
    [DllImport(GL_LIBRARY)] private static extern void glFramebufferRenderbuffer(int target, int attachment, int renderbuffertarget, uint renderbuffer);
    [DllImport(GL_LIBRARY)] private static extern int glCheckFramebufferStatus(int target);
    [DllImport(GL_LIBRARY)] private static extern IntPtr glGetString(int name);

    private readonly int width;
    private readonly int height;
    private readonly int mythread;
    private readonly ConcurrentQueue<Action> actions = new();
    private readonly ConcurrentQueue<Action> inputQueue = new();
    private readonly ManualResetEventSlim wake = new(false);
    private readonly Stopwatch clock = Stopwatch.StartNew();

    private GameView view = null!;
    private EAGLContext context = null!;
    private uint colorRenderbuffer;
    private uint depthRenderbuffer;
    private uint framebuffer;
    private IntPtr glLibrary;

    private bool running;
    private volatile bool waitForEvent;
    private int waitTimeout = 2000;
    private bool isVsync = true;
    private bool _relativeMouseMode;
    private string title = "LibreLancer";
    private string? screenshotPath;
    private bool screenshotRequested;
    private double totalTime;
    private double renderFrequency;
    private double frameTime;
    private double lastResumeTime;
    private double autoTestLogTimer;
    private double autoTestShotTimer;
    private int autoTestShotIndex;
    private int profFrames;
    private double profWall;
    private double profUpdate;
    private double profDraw;
    private double profPresent;
    private double profMaxFrame;
    private int autoTestTimedShots;

    // Touch gesture state (game thread only)
    private struct TouchState
    {
        public float StartX, StartY, LastX, LastY;
        public bool Moved;
        public double StartTime;
    }
    private readonly Dictionary<long, TouchState> activeTouches = new();
    private double gestureStartTime;
    private bool gestureHadMulti;
    private float twoFingerLastY;
    private float twoFingerMoved;
    private MouseButtons pressedThisFrame;
    private MouseButtons doRelease;
    private double touchSlop;

    // FPS averaging (same as SDL3Game)
    private const int FPS_MAXSAMPLES = 50;
    private int tickindex;
    private double ticksum;
    private readonly double[] ticklist = new double[FPS_MAXSAMPLES];
    private int timeindex;
    private double timesum;
    private readonly double[] timelist = new double[FPS_MAXSAMPLES];

    public Mouse Mouse { get; } = new();
    public Keyboard Keyboard { get; } = new();
    public ScreenshotSaveHandler? OnScreenshotSave { get; set; }
    public RenderContext RenderContext { get; private set; } = null!;
    public string? Renderer { get; private set; }

    public float DpiScale => RenderScale;
    public int Width => width;
    public int Height => height;
    public bool IsFullScreen { get; set; } = true;
    public Point MinimumWindowSize { get; set; }
    public bool Focused => true;
    public bool EventsThisFrame { get; private set; }
    public bool RelativeMouseMode
    {
        get => _relativeMouseMode;
        set => _relativeMouseMode = value;
    }
    public string Title
    {
        get => title;
        set => title = value;
    }
    public double TotalTime => totalTime;
    public double TimerTick => clock.Elapsed.TotalSeconds;
    public double RenderFrequency => renderFrequency;
    public double FrameTime => frameTime;
    public CursorKind CursorKind { get; set; }

    public UIKitGame(int w, int h, bool allowScreensaver)
    {
        mythread = Environment.CurrentManagedThreadId;
        width = w;
        height = h;
    }

    // ---------- IUIThread ----------

    public void QueueUIThread(Action work)
    {
        actions.Enqueue(work);
        InterruptWait();
    }

    public bool IsUiThread() => Environment.CurrentManagedThreadId == mythread;

    // ---------- Window / loop ----------

    public void SetWindowIcon(int width, int height, ReadOnlySpan<Bgra8> data)
    {
    }

    public void BringToFront()
    {
    }

    public void SetFullScreen(bool fullscreen) => IsFullScreen = fullscreen;

    public void SetVSync(bool vsync) => isVsync = vsync;

    public void Yield() => Thread.Sleep(0);

    public void WaitForEvent(int timeout = 2000)
    {
        waitForEvent = true;
        waitTimeout = timeout;
    }

    public void InterruptWait()
    {
        try
        {
            wake.Set();
        }
        catch (ObjectDisposedException)
        {
        }
    }

    public void Screenshot(string filename)
    {
        screenshotPath = filename;
        screenshotRequested = true;
    }

    public void Exit()
    {
        running = false;
        InterruptWait();
    }

    public void Crashed()
    {
        running = false;
        InterruptWait();
    }

    // ---------- Clipboard (text and L85 binary arrays, like the SDL backends) ----------

    private static T OnMain<T>(Func<T> func)
    {
        if (NSThread.IsMain)
            return func();
        T result = default!;
        UIApplication.SharedApplication.InvokeOnMainThread(() => result = func());
        return result;
    }

    private static void OnMain(Action action)
    {
        if (NSThread.IsMain)
            action();
        else
            UIApplication.SharedApplication.InvokeOnMainThread(action);
    }

    private static string? PasteboardString => OnMain(() =>
    {
        var s = UIPasteboard.General.String;
        return s;
    });

    private static void SetPasteboardString(string? text) => OnMain(() =>
    {
        if (text == null)
            UIPasteboard.General.String = "";
        else
            UIPasteboard.General.String = text;
    });

    public ClipboardContents ClipboardStatus()
    {
        var text = PasteboardString;
        if (text == null)
            return ClipboardContents.None;
        return L85.IsL85String(text) ? ClipboardContents.Array : ClipboardContents.Text;
    }

    public string? GetClipboardText()
    {
        var text = PasteboardString;
        return text != null && L85.IsL85String(text) ? "" : text;
    }

    public void SetClipboardText(string? text) => SetPasteboardString(text);

    public byte[]? GetClipboardArray()
    {
        var text = PasteboardString;
        return text != null && L85.IsL85String(text) ? L85.FromL85String(text) : [];
    }

    public void SetClipboardArray(byte[] array) => SetPasteboardString(L85.ToL85String(array));

    // ---------- Text input ----------

    public void EnableTextInput() => OnMain(() =>
    {
        view?.BecomeFirstResponder();
    });

    public void DisableTextInput() => OnMain(() =>
    {
        view?.ResignFirstResponder();
    });

    public void SetTextInputRect(Rectangle? rect)
    {
        // The software keyboard covers the bottom of the screen on iPad; nothing to scroll here.
    }

    // ---------- Input queue (called from the main thread) ----------

    internal void EnqueueTouch(long id, int phase, float x, float y)
    {
        inputQueue.Enqueue(() => ProcessTouch(id, phase, x, y));
    }

    internal void EnqueueText(string text)
    {
        inputQueue.Enqueue(() => Keyboard.OnTextInput(text));
    }

    internal void EnqueueBackspace()
    {
        inputQueue.Enqueue(() =>
        {
            Keyboard.OnKeyDown(Keys.Backspace, KeyModifiers.None, false);
            Keyboard.OnKeyUp(Keys.Backspace, KeyModifiers.None);
        });
    }

    internal void EnqueueKey(Keys key, bool down)
    {
        inputQueue.Enqueue(() =>
        {
            if (down)
                Keyboard.OnKeyDown(key, KeyModifiers.None, false);
            else
                Keyboard.OnKeyUp(key, KeyModifiers.None);
        });
    }

    private void ProcessTouch(long id, int phase, float x, float y)
    {
        EventsThisFrame = true;
        var now = clock.Elapsed.TotalSeconds;
        if (touchSlop <= 0)
            touchSlop = 12.0 * RenderScale;

        switch (phase)
        {
            case 0: // began
            {
                if (activeTouches.Count == 0)
                {
                    gestureStartTime = now;
                    gestureHadMulti = false;
                    twoFingerMoved = 0;
                }
                activeTouches[id] = new TouchState
                {
                    StartX = x, StartY = y, LastX = x, LastY = y, StartTime = now, Moved = false
                };
                if (activeTouches.Count == 1)
                {
                    if (!RelativeMouseMode)
                    {
                        Mouse.X = (int)x;
                        Mouse.Y = (int)y;
                        Mouse.Buttons |= MouseButtons.Left;
                        pressedThisFrame |= MouseButtons.Left;
                        Mouse.OnMouseDown(MouseButtons.Left);
                    }
                }
                else
                {
                    gestureHadMulti = true;
                    if (activeTouches.Count == 2)
                        twoFingerLastY = AverageTouchY();
                }
                break;
            }
            case 1: // moved
            {
                if (!activeTouches.TryGetValue(id, out var st))
                    break;
                var dx = x - st.LastX;
                var dy = y - st.LastY;
                st.LastX = x;
                st.LastY = y;
                if (MathF.Abs(x - st.StartX) > touchSlop || MathF.Abs(y - st.StartY) > touchSlop)
                    st.Moved = true;
                activeTouches[id] = st;

                if (activeTouches.Count == 1)
                {
                    if (RelativeMouseMode)
                    {
                        Mouse.X = Math.Clamp(Mouse.X + (int)dx, 0, width - 1);
                        Mouse.Y = Math.Clamp(Mouse.Y + (int)dy, 0, height - 1);
                        Mouse.OnMouseMove((int)dx, (int)dy);
                    }
                    else
                    {
                        Mouse.X = (int)Math.Clamp(x, 0, width - 1);
                        Mouse.Y = (int)Math.Clamp(y, 0, height - 1);
                        Mouse.OnMouseMove((int)dx, (int)dy);
                    }
                }
                else if (activeTouches.Count == 2)
                {
                    var avgY = AverageTouchY();
                    var d = avgY - twoFingerLastY;
                    twoFingerLastY = avgY;
                    twoFingerMoved += MathF.Abs(d);
                    if (MathF.Abs(d) > 0.01f)
                        Mouse.OnMouseWheel(0, -d * 0.05f);
                }
                break;
            }
            case 2: // ended
            case 3: // cancelled
            {
                if (!activeTouches.TryGetValue(id, out var st))
                    break;
                activeTouches.Remove(id);
                var duration = now - st.StartTime;
                if (activeTouches.Count == 0)
                {
                    if (gestureHadMulti)
                    {
                        // two-finger tap = right click
                        if (twoFingerMoved < touchSlop * 2 && now - gestureStartTime < 0.4)
                        {
                            Mouse.Buttons |= MouseButtons.Right;
                            pressedThisFrame |= MouseButtons.Right;
                            Mouse.OnMouseDown(MouseButtons.Right);
                            Mouse.OnMouseUp(MouseButtons.Right);
                            doRelease |= MouseButtons.Right;
                        }
                    }
                    else if (RelativeMouseMode)
                    {
                        // tap = left click, drag = steer (no fire)
                        if (!st.Moved && duration < 0.35)
                        {
                            Mouse.Buttons |= MouseButtons.Left;
                            pressedThisFrame |= MouseButtons.Left;
                            Mouse.OnMouseDown(MouseButtons.Left);
                            Mouse.OnMouseUp(MouseButtons.Left);
                            doRelease |= MouseButtons.Left;
                        }
                    }
                    else
                    {
                        Mouse.Buttons &= ~MouseButtons.Left;
                        Mouse.OnMouseUp(MouseButtons.Left);
                    }
                }
                else if (activeTouches.Count == 2)
                {
                    twoFingerLastY = AverageTouchY();
                }
                break;
            }
        }
    }

    private float AverageTouchY()
    {
        float sum = 0;
        foreach (var t in activeTouches.Values)
            sum += t.LastY;
        return activeTouches.Count > 0 ? sum / activeTouches.Count : 0;
    }

    // ---------- Main loop ----------

    public void Run(Game loop)
    {
        FLLog.Info("Engine", "Version: " + Platform.GetInformationalVersion<Game>());
        view = UIKitHost.View ?? throw new InvalidOperationException("UIKitHost.CreateWindow() was not called");
        var layer = (CAEAGLLayer)view.Layer;

        // --- EAGL context (OpenGL ES 3.0) and drawable framebuffer ---
        context = new EAGLContext(EAGLRenderingAPI.OpenGLES3);
        if (context == null || !EAGLContext.SetCurrentContext(context))
        {
            FLLog.Error("GL", "Could not create an OpenGL ES 3.0 context");
            return;
        }

        glGenRenderbuffers(1, out colorRenderbuffer);
        glBindRenderbuffer(GL_RENDERBUFFER, colorRenderbuffer);
        if (!context.RenderBufferStorage(GL_RENDERBUFFER, layer))
        {
            FLLog.Error("GL", "EAGL renderbufferStorage failed");
            return;
        }
        glGetRenderbufferParameteriv(GL_RENDERBUFFER, GL_RENDERBUFFER_WIDTH, out int rbW);
        glGetRenderbufferParameteriv(GL_RENDERBUFFER, GL_RENDERBUFFER_HEIGHT, out int rbH);

        glGenFramebuffers(1, out framebuffer);
        glBindFramebuffer(GL_FRAMEBUFFER, framebuffer);
        glFramebufferRenderbuffer(GL_FRAMEBUFFER, GL_COLOR_ATTACHMENT0, GL_RENDERBUFFER, colorRenderbuffer);

        glGenRenderbuffers(1, out depthRenderbuffer);
        glBindRenderbuffer(GL_RENDERBUFFER, depthRenderbuffer);
        glRenderbufferStorage(GL_RENDERBUFFER, GL_DEPTH24_STENCIL8_OES, rbW, rbH);
        glFramebufferRenderbuffer(GL_FRAMEBUFFER, GL_DEPTH_ATTACHMENT, GL_RENDERBUFFER, depthRenderbuffer);
        glFramebufferRenderbuffer(GL_FRAMEBUFFER, GL_STENCIL_ATTACHMENT, GL_RENDERBUFFER, depthRenderbuffer);

        var status = glCheckFramebufferStatus(GL_FRAMEBUFFER);
        if (status != GL_FRAMEBUFFER_COMPLETE)
        {
            FLLog.Error("GL", $"EAGL framebuffer incomplete: 0x{status:X}");
            return;
        }
        glBindRenderbuffer(GL_RENDERBUFFER, colorRenderbuffer);
        glBindFramebuffer(GL_FRAMEBUFFER, framebuffer);

        FLLog.Info("GL", $"EAGL drawable: {rbW}x{rbH} (scale {RenderScale})");

        // --- GL entry points ---
        glLibrary = NativeLibrary.Load(GL_LIBRARY);
        IntPtr GetProc(string name) =>
            NativeLibrary.TryGetExport(glLibrary, name, out var addr) ? addr : IntPtr.Zero;

        var renderBackend = GLRenderContext.CreateExternal(GetProc, framebuffer, rbW, rbH, true);
        if (renderBackend == null)
        {
            FLLog.Error("GL", "Failed to initialise the OpenGL ES 3.0 renderer");
            return;
        }
        Renderer = renderBackend.GetRenderer();
        FLLog.Info("Graphics", $"Renderer: {Renderer}");
        FLLog.Info("iOS", "Creating RenderContext");
        RenderContext = new RenderContext(renderBackend);
        FLLog.Info("Graphics", $"Max Anisotropy: {RenderContext.MaxAnisotropy}");
        FLLog.Info("Graphics", $"Max AA: {RenderContext.MaxAntialias}");

        view.Game = this;
        FLLog.Info("iOS", "Calling OnLoad");
        loop.OnLoad();
        FLLog.Info("iOS", "OnLoad complete");
        UIKitHost.Overlay?.SetVisible(true);

        FrameProfiler.Enabled = UIKitHost.AutoTest;
        FrameProfiler.Detailed = UIKitHost.AutoTest && UIKitHost.AutoProfile;
        running = true;
        clock.Restart();
        double last = 0;
        double elapsed = 0;
        lastResumeTime = 0;
        bool wasSuspended = false;

        while (running)
        {
            if (UIKitHost.Suspended)
            {
                wasSuspended = true;
                Thread.Sleep(16);
                continue;
            }
            if (wasSuspended)
            {
                wasSuspended = false;
                // Don't feed the whole background time as one huge frame
                last = clock.Elapsed.TotalSeconds;
                elapsed = 0;
                wake.Reset();
            }

            EventsThisFrame = false;
            Mouse.Buttons &= ~doRelease;
            doRelease = 0;
            pressedThisFrame = 0;

            bool eventWaited = false;
            if (waitForEvent)
            {
                waitForEvent = false;
                eventWaited = wake.Wait(waitTimeout);
                wake.Reset();
            }

            Mouse.Wheel = 0;
            if (eventWaited)
                EventsThisFrame = true;
            while (inputQueue.TryDequeue(out var input))
            {
                EventsThisFrame = true;
                input();
            }
            Mouse.Wheel /= 2.5f;

            if (!running)
                break;

            RenderContext.Backend.QueryFences();
            while (actions.TryDequeue(out var work))
            {
                EventsThisFrame = true;
                work?.Invoke();
            }
            RenderContext.BeginFrame();

            double profStart = clock.Elapsed.TotalSeconds;
            totalTime = profStart;
            loop.OnUpdate(elapsed);
            if (!running)
                break;
            double profAfterUpdate = clock.Elapsed.TotalSeconds;
            loop.OnDraw(elapsed);
            RenderContext.EndFrame();

            var tk = profAfterUpdate - profStart;
            frameTime = CalcAverageTime(tk);
            if (screenshotRequested)
            {
                var scr = RenderContext.Backend.SwapAndTakeScreenshot(IntPtr.Zero, isVsync, IsFullScreen);
                OnScreenshotSave?.Invoke(screenshotPath, scr.Width, scr.Height, scr.Data);
                screenshotRequested = false;
            }
            else
            {
                RenderContext.Backend.SwapWindow(IntPtr.Zero, isVsync, IsFullScreen);
            }
            double profAfterDraw = clock.Elapsed.TotalSeconds;
            Present();
            double profEnd = clock.Elapsed.TotalSeconds;

            if (UIKitHost.AutoTest)
            {
                profFrames++;
                profWall += profEnd - profStart;
                profUpdate += (profAfterUpdate - profStart) * 1000.0;
                profDraw += (profAfterDraw - profAfterUpdate) * 1000.0;
                profPresent += (profEnd - profAfterDraw) * 1000.0;
                var frameMs = (profEnd - profStart) * 1000.0;
                if (frameMs > profMaxFrame) profMaxFrame = frameMs;
                autoTestLogTimer += elapsed;
                autoTestShotTimer += elapsed;
                if (autoTestLogTimer >= 2.0)
                {
                    autoTestLogTimer = 0;
                    double n = Math.Max(profFrames, 1);
                    double wall = Math.Max(profWall, 1e-6);
                    var report = FrameProfiler.ReportAndReset(profFrames);
                    FLLog.Info("AutoTest", $"fps={n / wall:F1} frameMs={wall * 1000.0 / n:F1} upd={profUpdate / n:F1} draw={profDraw / n:F1} pres={profPresent / n:F1} maxFrame={profMaxFrame:F0} t={clock.Elapsed.TotalSeconds:F1}s {report}");
                    profFrames = 0;
                    profWall = profUpdate = profDraw = profPresent = profMaxFrame = 0;
                }
                // A few late timed screenshots (bar cutscene + normal bar) even without autoshots.
                if (autoTestTimedShots < 36 && clock.Elapsed.TotalSeconds >= 150.0 + autoTestTimedShots * 10.0)
                {
                    try
                    {
                        var home = Environment.GetEnvironmentVariable("HOME") ?? ".";
                        var dir = System.IO.Path.Combine(home, "Documents", "Librelancer");
                        System.IO.Directory.CreateDirectory(dir);
                        var stamp = 150 + autoTestTimedShots * 10;
                        var path = System.IO.Path.Combine(dir, $"diag_time_{stamp:000}.png");
                        autoTestTimedShots++;
                        loop.Screenshot(path);
                        FLLog.Info("AutoTest", "Timed screenshot " + path);
                    }
                    catch (Exception ex)
                    {
                        FLLog.Warning("AutoTest", "Timed screenshot failed: " + ex.Message);
                        autoTestTimedShots++;
                    }
                }
                if (UIKitHost.AutoShots && autoTestShotTimer >= 5.0 && autoTestShotIndex < 60)
                {
                    autoTestShotTimer = 0;
                    try
                    {
                        var home = Environment.GetEnvironmentVariable("HOME") ?? ".";
                        var dir = System.IO.Path.Combine(home, "Documents", "Librelancer");
                        System.IO.Directory.CreateDirectory(dir);
                        var path = System.IO.Path.Combine(dir, $"diag_auto_{autoTestShotIndex:00}.png");
                        autoTestShotIndex++;
                        loop.Screenshot(path);
                        FLLog.Info("AutoTest", "Screenshot " + path);
                    }
                    catch (Exception ex)
                    {
                        FLLog.Warning("AutoTest", "Screenshot request failed: " + ex.Message);
                    }
                }
            }

            elapsed = clock.Elapsed.TotalSeconds - last;
            if (elapsed <= 0)
                elapsed = 0;
            renderFrequency = 1.0 / Math.Max(CalcAverageTick(elapsed), 1e-6);
            last = clock.Elapsed.TotalSeconds;
            totalTime = last;
        }

        loop.OnCleanup();
        RenderContext.Backend.Dispose();
        view.Game = null;
        EAGLContext.SetCurrentContext(null);
    }

    private void Present()
    {
        // presentRenderbuffer presents whichever renderbuffer is bound to GL_RENDERBUFFER
        glBindRenderbuffer(GL_RENDERBUFFER, colorRenderbuffer);
        context.PresentRenderBuffer(GL_RENDERBUFFER);
    }

    private double CalcAverageTick(double newtick)
    {
        ticksum -= ticklist[tickindex];
        ticksum += newtick;
        ticklist[tickindex] = newtick;
        if (++tickindex == FPS_MAXSAMPLES)
            tickindex = 0;
        return ticksum / FPS_MAXSAMPLES;
    }

    private double CalcAverageTime(double newtick)
    {
        timesum -= timelist[timeindex];
        timesum += newtick;
        timelist[timeindex] = newtick;
        if (++timeindex == FPS_MAXSAMPLES)
            timeindex = 0;
        return timesum / FPS_MAXSAMPLES;
    }
}
#endif
