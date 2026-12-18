// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading;

#pragma warning disable 0649
namespace LibreLancer.Graphics.Backends.OpenGL;

internal static unsafe partial class GL
{

    public static unsafe void ShaderSource(uint shader, string s)
    {
        var bytes = new byte[s.Length + 1];
        Encoding.ASCII.GetBytes (s, 0, s.Length, bytes, 0);
        bytes [s.Length] = 0;
        int len = s.Length;
        fixed(byte* ptr = bytes) {
            var intptr = (IntPtr)ptr;
            _glShaderSource (shader, 1,  &intptr, IntPtr.Zero);
        }
    }

    public static uint GenBuffer()
    {
        uint buf;
        GenBuffers (1, out buf);
        return buf;
    }

    public static void DeleteBuffer(uint buffer)
    {
        DeleteBuffers (1, ref buffer);
    }
    public static void DeleteVertexArray(uint buffer)
    {
        DeleteVertexArrays (1, ref buffer);
    }

    public static unsafe void DrawBuffer(int buffer)
    {
        if (GLES)
            _glDrawBuffers(1, &buffer);
        else
            _glDrawBuffer(buffer);
    }
    public static uint GenFramebuffer()
    {
        uint fbo;
        GenFramebuffers (1, out fbo);
        return fbo;
    }
    public static uint GenRenderbuffer()
    {
        uint rbo;
        GenRenderbuffers (1, out rbo);
        return rbo;
    }
    public static void DeleteFramebuffer(uint framebuffer)
    {
        DeleteFramebuffers (1, ref framebuffer);
    }

    public static void DeleteRenderbuffer(uint renderbuffer)
    {
        DeleteRenderbuffers (1, ref renderbuffer);
    }

    public static uint GenTexture()
    {
        uint tex;
        GenTextures(1, out tex);
        return tex;
    }

    public static void DeleteTexture(uint tex)
    {
        DeleteTextures(1, ref tex);
    }


    [SuppressUnmanagedCodeSecurity]
    public delegate void GlDebugProcKHR(int source, int type, uint id, int severity, int length, IntPtr message,
        IntPtr userparam);

    public static bool GLES = false;
    // OpenGL ES 3.1 / 3.2 capabilities (GLES 3.0 is the baseline supported by this backend)
    public static bool GLES31 = false;
    public static bool GLES32 = false;
    // Framebuffer object id of the window/screen. 0 on desktop GL and EGL/GLX, but non-zero on
    // EAGL (iOS) and SDL2's UIKit backend, where the drawable is wrapped in a real FBO.
    public static uint ScreenFramebuffer = 0;
    public static bool DesktopGL4 = false;
    public static bool GL430 = false;
    public static int VersionInteger = 0;

    private static Dictionary<int, string> errors = null!;
    public static bool ErrorChecking = false;
    public static GLExtensions Extensions = null!;
    public static Func<string,IntPtr>? LastGetProcAddress;

    public static void UseARBInstanceDivisor()
    {
        if (LastGetProcAddress == null)
            return;
        _glVertexAttribDivisor = (delegate* unmanaged<uint, uint, void>)LastGetProcAddress("glVertexAttribDivisorARB");
    }

    public static void LoadSDL(Func<string,IntPtr> getProcAddress)
    {
        LoadCore(getProcAddress);
    }

    /// <summary>
    /// Initialise the GL bindings against an already-current context on a platform that manages
    /// its own GL context (e.g. EAGL on iOS) instead of SDL.
    /// </summary>
    public static void LoadNative(Func<string,IntPtr> getProcAddress, bool isGles)
    {
        GLES = isGles;
        LoadCore(getProcAddress);
    }

    private static void LoadCore(Func<string,IntPtr> getProcAddress)
    {
        LastGetProcAddress = getProcAddress;
        tid = Environment.CurrentManagedThreadId;
        errors = new Dictionary<int, string>();
        errors.Add(0x0500, "Invalid Enum");
        errors.Add(0x0501, "Invalid Value");
        errors.Add(0x0502, "Invalid Operation");
        errors.Add(0x0503, "Stack Overflow");
        errors.Add(0x0504, "Stack Underflow");
        errors.Add(0x0505, "Out Of Memory");
        errors.Add(0x0506, "Invalid Framebuffer Operation");
        Load(getProcAddress, GLES);
        Extensions = new GLExtensions();
        if (GL.Extensions.DebugInfo)
        {
            Enable(GL_DEBUG_OUTPUT_KHR);
            DebugMessageControl(GL_DEBUG_SOURCE_SHADER_COMPILER, GL_DONT_CARE, GL_DONT_CARE, 0, IntPtr.Zero, false);
            DebugMessageControl(GL_DEBUG_SOURCE_OTHER, GL_DONT_CARE, GL_DONT_CARE, 0, IntPtr.Zero, false);
            DebugMessageControl(GL_DONT_CARE, GL_DEBUG_TYPE_PERFORMANCE, GL_DONT_CARE, 0, IntPtr.Zero, false);
            DebugMessageControl(GL_DONT_CARE, GL_DONT_CARE, GL_DEBUG_SEVERITY_LOW, 0, IntPtr.Zero, false);
            _glDebugMessageCallback(Marshal.GetFunctionPointerForDelegate(DebugCallback), IntPtr.Zero);
        }
#if DEBUG
            ErrorChecking = true;
#endif
    }

    /// <summary>
    /// Select the draw buffer for whichever framebuffer is currently bound as the screen.
    /// On GLES glDrawBuffer does not exist, glDrawBuffers must be used, and the accepted enum
    /// depends on whether the screen is FBO 0 (GL_BACK) or an FBO (GL_COLOR_ATTACHMENT0).
    /// </summary>
    public static unsafe void DrawScreenBuffer()
    {
        if (GLES)
        {
            int buffer = ScreenFramebuffer == 0 ? GL_BACK : GL_COLOR_ATTACHMENT0;
            _glDrawBuffers(1, &buffer);
        }
        else
        {
            _glDrawBuffer(ScreenFramebuffer == 0 ? GL_BACK : GL_COLOR_ATTACHMENT0);
        }
    }

    private static GlDebugProcKHR DebugCallback = DebugCallbackHandler;

#if __IOS__
    [ObjCRuntime.MonoPInvokeCallback(typeof(GlDebugProcKHR))]
#endif
    private static void DebugCallbackHandler(int source, int type, uint id, int severity, int length, IntPtr message,
        IntPtr userparam)
    {
        //higher severity = lower enum value (why khronos?)
        if (type == GL_DEBUG_TYPE_ERROR &&
            severity < GL_DEBUG_SEVERITY_LOW) {
            FLLog.Info("GL_KHR_debug", $"{Marshal.PtrToStringUTF8(message)}");
        }
        else {
            FLLog.Debug("GL_KHR_debug", $"{Marshal.PtrToStringUTF8(message)}");
        }
    }


    public static bool CheckStringSDL(bool checkGles = false)
    {
        if(SDL3.Supported)
            _glGetString = (delegate*unmanaged<int, byte*>) SDL3.SDL_GL_GetProcAddress("glGetString");
        else
            _glGetString = (delegate*unmanaged<int, byte*>) SDL2.SDL_GL_GetProcAddress("glGetString");
        var str = GetString(GL_VERSION);
        FLLog.Info("GL", "Version String: " + GetString(GL_VERSION));
        if (checkGles) return str.StartsWith("OpenGL ES 3");
        var major = int.Parse(str[0].ToString());
        DesktopGL4 = major >= 4;
        return major >= 3;
    }

    public static string GetProgramInfoLog(uint program)
    {
        int len;
        using var ptr = UnsafeHelpers.Allocate (4096);
        _glGetProgramInfoLog (program, 4096,  &len, (IntPtr)ptr);
        var str = Marshal.PtrToStringAnsi ((IntPtr)ptr, len);
        return str;
    }

    public static string GetShaderInfoLog(uint shader)
    {
        int len;
        using var ptr = UnsafeHelpers.Allocate (4096);
        _glGetShaderInfoLog (shader, 4096,  &len, (IntPtr)ptr);
        var str = Marshal.PtrToStringAnsi ((IntPtr)ptr, len);
        return str;
    }

    private static int tid;
    public static void ErrorCheck()
    {
        if (!ErrorChecking)
        {
            return;
        }

        if (Environment.CurrentManagedThreadId != tid)
        {
            throw new InvalidOperationException("Called GL off the main thread");
        }

        var err = GetError();

        if (err == 0)
        {
            return;
        }

        var str = errors.GetValueOrDefault(err, "Unknown Error");
        throw new Exception("GL Error: " + str);
    }

    public static bool FrameHadErrors()
    {
        bool hasErrors = false;
        var err = GetError ();
        while (err != 0) {
            hasErrors = true;
            err = GetError ();
        }
        return hasErrors;
    }

}
#pragma warning restore 0649
