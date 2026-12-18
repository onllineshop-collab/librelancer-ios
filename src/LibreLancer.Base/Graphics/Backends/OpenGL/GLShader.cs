// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Collections.Generic;

namespace LibreLancer.Graphics.Backends.OpenGL;

internal record struct GLTextureInfo(string Identifier, int Unit, int Sampler);

internal class GLShader : IShader
{
    private uint programID = 0;
    private GLRenderContext context;

    private record struct GLInputInfo(int Location, string Identifier);



    private record struct UniformBlockDescription(int Location, int SizeBytes, bool Integer, string Identifier);

    private record struct GLStorageBuffer(int Location, int MaxElements, string Identifier);



    private UniformBlockStore blocks;

    private int blocksInteger = 0;
    public GLTextureInfo[] Textures;

    public List<int> UsedStorageBindings = [];

    // Not functional on some versions of Intel's windows shader compiler:
    // #extension GL_ARB_shader_image_load_store: require
    // #extension GL_ARB_shader_storage_buffer_object: require

    // Note GL_SHADING_LANGUAGE_VERSION will only report what is
    // requested by the GL context version  (3.1) on Intel's windows
    // driver, so we can't query for that. Gate behind GL 4.3 entirely
    // to escape this.
    private const string SSBO_ENABLED_VERSION = @"#version 430 core
#define USE_SSBO 1
";

    private int flipLocation;
    private float flipUniform;

    public unsafe GLShader(GLRenderContext context, ReadOnlySpan<byte> program)
    {
        this.context = context;

        Span<byte> sig = stackalloc byte[4];
        var reader = new SpanReader(ShaderBytecodes.GetGLSL(program));
        reader.Span.Slice(reader.Offset, sig.Length).CopyTo(sig);
        reader.Offset += 4;
        if (!sig.SequenceEqual("\0GL\0"u8))
            throw new Exception("GLSL shader corrupt");
        var inputs = new GLInputInfo[reader.ReadVarUInt32()];
        for (int i = 0; i < inputs.Length; i++)
        {
            inputs[i] = new((int)reader.ReadVarUInt32(), reader.ReadStringUTF8());
        }
        Textures = new GLTextureInfo[reader.ReadVarUInt32()];
        for (int i = 0; i < Textures.Length; i++)
        {
            Textures[i] = new(reader.ReadStringUTF8(), (int)reader.ReadVarUInt32(), (int)reader.ReadVarUInt32());
        }
        var buffers = new GLStorageBuffer[reader.ReadVarUInt32()];
        for (int i = 0; i < buffers.Length; i++)
        {
            buffers[i] = new GLStorageBuffer((int)reader.ReadVarUInt32(), (int)reader.ReadVarUInt32(),
                reader.ReadStringUTF8());
        }
        var uniforms = new UniformBlockDescription[reader.ReadVarUInt32()];
        for (int i = 0; i < uniforms.Length; i++)
        {
            uniforms[i] = new UniformBlockDescription((int)reader.ReadVarUInt32(), (int)reader.ReadVarUInt32(), reader.ReadBoolean(), reader.ReadStringUTF8());
        }

        string vertexSource = reader.ReadStringUTF8();
        string fragmentSource = reader.ReadStringUTF8();
        // defines must exist for #if on GLES
        var version = GL.GLES
            ? "#version 300 es\n#define USE_SSBO 0\nprecision highp float;\nprecision highp int;\n"
            : context.SSBO ? SSBO_ENABLED_VERSION : "#version 140\n#define USE_SSBO 0\n";

        //compile shaders
        var vertexHandle = GL.CreateShader (GL.GL_VERTEX_SHADER);
        var fragmentHandle = GL.CreateShader (GL.GL_FRAGMENT_SHADER);
        GL.ShaderSource(vertexHandle, version + vertexSource);
        GL.ShaderSource(fragmentHandle, version + fragmentSource);
        GL.CompileShader(vertexHandle);
        int status;
        GL.GetShaderiv (vertexHandle, GL.GL_COMPILE_STATUS, out status);
        if (status == 0)
        {
            var vertexLog = GL.GetShaderInfoLog(vertexHandle).Trim();
            FLLog.Error("GL", $"Compile log\n{vertexLog}");
            throw new Exception ($"Vertex shader compilation failed.\n{vertexLog}");
        }
        GL.CompileShader(fragmentHandle);
        GL.GetShaderiv (fragmentHandle, GL.GL_COMPILE_STATUS, out status);
        if (status == 0)
        {
            var fragmentLog = GL.GetShaderInfoLog(fragmentHandle).Trim();
            FLLog.Error("GL", $"Compile log\n{fragmentLog}");
            throw new Exception ($"Fragment shader compilation failed.\n{fragmentLog}");
        }
        programID = GL.CreateProgram();
        GL.AttachShader(programID, vertexHandle);
        GL.AttachShader(programID, fragmentHandle);
        //bind locations
        foreach (var binding in inputs)
        {
            GL.BindAttribLocation(programID, (uint)binding.Location, binding.Identifier);
        }
        //link
        GL.LinkProgram(programID);
        GL.GetProgramiv (programID, GL.GL_LINK_STATUS, out status);
        if (status == 0) {
            Console.WriteLine (GL.GetProgramInfoLog (programID));
            throw new Exception ("Program link failed");
        }
        // delete shader objects
        // these are no longer required as the program object contains everything needed
        GL.DetachShader(programID, vertexHandle);
        GL.DetachShader(programID, fragmentHandle);
        GL.DeleteShader(vertexHandle);
        GL.DeleteShader(fragmentHandle);
        // Set up uniforms
        flipLocation = GetLocation("_spv_vertex_flip");
        int blockMax = 0;
        int bSet = 0;
        foreach (var uniform in uniforms)
        {
            var loc = GetLocation(uniform.Identifier);
            if (loc == -1) // Blocks can be eliminated by implementation
            {
                FLLog.Debug("Shader", $"Block removed {uniform.Identifier}");
                continue;
            }
            blockMax = Math.Max(blockMax, uniform.Location + 1);
            bSet |= (1 << uniform.Location);
        }
        blocks = new UniformBlockStore(blockMax);
        blocks.BlocksSet = bSet;

        // Array indices can be eliminated by the GLSL compiler, check new lengths
        foreach (var uniform in uniforms)
        {
            if ((bSet & (1 << uniform.Location)) == 0)
                continue;
            int length = uniform.SizeBytes / 16;
            for (int i = 0; i < length; i++)
            {
                // Foolproof. There is a GL call to get the length of an array,
                // but it has been reported online as unreliable on some old drivers.
                var identifier = $"{uniform.Identifier}[{i}]";
                if (GetLocation(identifier) == -1)
                {
                    FLLog.Debug("Shader", $"{uniform.Identifier}[{uniform.SizeBytes / 16}] => {identifier}");
                    length = i;
                    break;
                }
            }
            blocks.Blocks[uniform.Location].VertexBinding =  GetLocation(uniform.Identifier);
            blocks.Blocks[uniform.Location].SizeInBytes = length * 16;
            if (uniform.Integer)
            {
                blocksInteger |= (1 << uniform.Location);
            }
        }
        blocks.CreateStorage();

        // Bind Textures
        context.ApplyShader(this);
        foreach (var binding in Textures)
        {
            GL.Uniform1i(GetLocation(binding.Identifier), binding.Unit);
        }

        // Bind storage
        if (context.SSBO)
        {
            foreach (var buf in buffers)
            {
                var index = GL.GetProgramResourceIndex(programID, GL.GL_SHADER_STORAGE_BLOCK, buf.Identifier);
                if (index != GL.GL_INVALID_INDEX)
                {
                    if(!UsedStorageBindings.Contains(buf.Location - 8))
                        UsedStorageBindings.Add(buf.Location - 8);
                    GL.ShaderStorageBlockBinding(programID, (uint)index, (uint)(buf.Location - 8));
                }
            }
        }
        else
        {
            foreach (var buf in buffers)
            {
                var index = GL.GetUniformBlockIndex(programID, buf.Identifier);
                if (index != GL.GL_INVALID_INDEX)
                {
                    if(!UsedStorageBindings.Contains(buf.Location - 8))
                        UsedStorageBindings.Add(buf.Location - 8);
                    GL.UniformBlockBinding(programID, (uint)index, (uint)(buf.Location - 8));
                }
            }
        }
    }

    public void SetUniformBlock<T>(int index, ref T data, bool forceUpdate) where T : unmanaged
    {
        blocks.SetUniformBlock(index, ref data, forceUpdate);
    }

    public bool HasUniformBlock(int index) => blocks.HasUniformBlock(index);
    public ref ulong UniformBlockTag(int index) => ref blocks.UniformBlockTag(index);

    private int GetLocation(string name)
    {
        return GL.GetUniformLocation(programID, name);
    }

    public void UseProgram(bool flipY)
    {
        long pt = FrameProfiler.BeginDetail();
        GLBind.UseProgram(programID);
        float flipValue = flipY ? -1f : 1f;
        // ReSharper disable once CompareOfFloatsByEqualityOperator
        if (flipLocation != -1 && flipUniform != flipValue)
        {
            flipUniform = flipValue;
            GL.Uniform1f(flipLocation, flipUniform);
        }
        FrameProfiler.MarkDetail(ProfSlot.ShaderUseSetup, ref pt);
        for (int i = 0; i < blocks.Blocks.Length; i++)
        {
            long bt = FrameProfiler.BeginDetail();
            bool changed = blocks.UpdateBlock(i, out var size);
            FrameProfiler.MarkDetail(ProfSlot.ShaderBlockCpu, ref bt);
            if (!changed)
                continue;
            ref var b = ref blocks.Blocks[i];
            if ((blocksInteger & (1 << i)) != 0)
            {
                GL.Uniform4iv(b.VertexBinding, size / 16, b.BlockCurrent);
            }
            else
            {
                GL.Uniform4fv(b.VertexBinding, size / 16, b.BlockCurrent);
            }
            FrameProfiler.MarkDetail(ProfSlot.ShaderBlockUpload, ref bt);
        }
    }
}
