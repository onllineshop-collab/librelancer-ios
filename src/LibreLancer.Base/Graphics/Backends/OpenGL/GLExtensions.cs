// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System.Collections.Generic;

namespace LibreLancer.Graphics.Backends.OpenGL;

internal class GLExtensions
{
    public List<string> ExtensionList;

    public bool S3TC;
    public bool RGTC;
    public bool ETC2;
    public bool BGRA;
    public bool DebugInfo;
    public bool Anisotropy;
    public bool BaseVertex;
    public bool Sync;
    public bool BaseInstance;
    public bool InstancedArrays;

    public GLExtensions()
    {
        var v = GL.GetString(GL.GL_VERSION);
        if (GL.GLES)
        {
            GL.VersionInteger = ParseGlesVersion(v);
            GL.GLES31 = GL.VersionInteger >= 310;
            GL.GLES32 = GL.VersionInteger >= 320;
        }
        else
        {
            GL.VersionInteger = int.Parse(v[0].ToString()) * 100 + int.Parse(v[2].ToString()) * 10;
        }

        FLLog.Info("GL", GL.GLES
            ? $"OpenGL ES {GL.VersionInteger / 100}.{(GL.VersionInteger / 10) % 10} (parsed from '{v}')"
            : $"OpenGL {GL.VersionInteger / 100}.{(GL.VersionInteger / 10) % 10}");

        GL.GetIntegerv (GL.GL_NUM_EXTENSIONS, out var n);
        ExtensionList = new List<string> (n);

        for (int i = 0; i < n; i++)
            ExtensionList.Add (GL.GetStringi (GL.GL_EXTENSIONS, i));

        FLLog.Info("GL", "Extensions: \n" + string.Join(", ", ExtensionList));
        S3TC = ExtensionList.Contains("GL_EXT_texture_compression_s3tc");
        // RGTC is supported on all GL4 desktop hardware (at least the extension is not reported on macOS)
        RGTC = (S3TC && GL.DesktopGL4) || ExtensionList.Contains("GL_EXT_texture_compression_rgtc");
        // ETC2/EAC is mandatory in OpenGL ES 3.0 and available on desktop GL 4.3+ (ARB_ES3_compatibility)
        ETC2 = GL.GLES || ExtensionList.Contains("GL_ARB_ES3_compatibility");
        BGRA = !GL.GLES || ExtensionList.Contains("GL_EXT_texture_format_BGRA8888");
        DebugInfo = ExtensionList.Contains("GL_KHR_debug");
        Anisotropy = ExtensionList.Contains("GL_EXT_texture_filter_anisotropic");

        if (DebugInfo)
            FLLog.Info("GL", "KHR_debug supported");

        FLLog.Info("GL", S3TC ? "S3TC extension supported" : "S3TC extension not supported");

        // Check Desktop GL 4.0 version as macOS does not report core extensions
        Sync = GL.DesktopGL4 || GL.GLES || ExtensionList.Contains("GL_ARB_sync");
        if (Sync) FLLog.Info("GL", "Fences available");
        else FLLog.Info("OpenGL", "Fences not available, falling back to synchronous texture download.");

        // glDrawElementsBaseVertex: desktop GL 3.2/ARB, or OpenGL ES 3.2 / OES_draw_elements_base_vertex.
        // It is NOT core in OpenGL ES 3.0 (the backend falls back to rebasing vertex attrib pointers).
        BaseVertex = GL.DesktopGL4 || GL.GLES32 ||
                     ExtensionList.Contains("GL_ARB_draw_elements_base_vertex") ||
                     ExtensionList.Contains("GL_OES_draw_elements_base_vertex") ||
                     ExtensionList.Contains("GL_EXT_draw_elements_base_vertex");
        if (BaseVertex) FLLog.Info("GL", "drawElementsBaseVertex available");
        else FLLog.Info("GL", "drawElementsBaseVertex unavailable, expect performance degradation.");

        // glDraw*InstancedBaseInstance: desktop ARB_base_instance or OpenGL ES 3.1+
        BaseInstance = GL.GLES31 || ExtensionList.Contains("GL_ARB_base_instance");
        if(BaseInstance) FLLog.Info("GL", "GL_ARB_base_instance available");
        else FLLog.Info("GL", "GL_ARB_base_instance unavailable, expect performance degradation.");

        // glVertexAttribDivisor: core in OpenGL ES 3.0 and desktop GL 3.3
        InstancedArrays = ExtensionList.Contains("GL_ARB_instanced_arrays") ||
                          GL.GLES || GL.VersionInteger >= 330;
        if (InstancedArrays && !GL.GLES && GL.VersionInteger < 330)
        {
            GL.UseARBInstanceDivisor();
        }
        if (!InstancedArrays)
        {
            FLLog.Info("GL", "GL version is not at least 3.3 and GL_ARB_instanced_arrays not supported.");
        }

        FLLog.Info("GL", RGTC ? "RGTC extension supported" : "RGTC extension not supported");
        FLLog.Info("GL", ETC2 ? "ETC2/EAC supported" : "ETC2/EAC not supported");
        FLLog.Info("GL", BGRA ? "BGRA texture format supported" : "BGRA texture format not supported");
    }

    private static int ParseGlesVersion(string versionString)
    {
        // "OpenGL ES 3.0 Mesa 20.0.0", "OpenGL ES 3.2 Apple A7 GPU", "OpenGL ES-CM 1.1" ...
        const string prefix = "OpenGL ES ";
        var idx = versionString.IndexOf(prefix, System.StringComparison.Ordinal);
        if (idx < 0)
            return 300; // assume baseline ES 3.0
        idx += prefix.Length;
        if (idx + 2 >= versionString.Length || !char.IsDigit(versionString[idx]))
            return 300;
        int major = versionString[idx] - '0';
        int minor = 0;
        if (idx + 2 < versionString.Length && versionString[idx + 1] == '.' && char.IsDigit(versionString[idx + 2]))
            minor = versionString[idx + 2] - '0';
        return major * 100 + minor * 10;
    }

}
