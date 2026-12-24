using System.Collections.Generic;
using System.IO;
using System;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace TrafficSim;

public class Shader : IDisposable
{
    public readonly int Handle;
    private readonly Dictionary<string, int> uniforms = new Dictionary<string, int>();

    public Shader(string vertPath, string fragPath)
    {
        string vertSource = File.ReadAllText(vertPath);
        string fragSource = File.ReadAllText(fragPath);
        int vert = Compile(ShaderType.VertexShader, vertSource);
        int frag = Compile(ShaderType.FragmentShader, fragSource);
        Handle = GL.CreateProgram();
        GL.AttachShader(Handle, vert);
        GL.AttachShader(Handle, frag);
        GL.LinkProgram(Handle);
        GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out int ok);
        if (ok == 0) throw new Exception("Link error: " + GL.GetProgramInfoLog(Handle));
        GL.DetachShader(Handle, vert);
        GL.DetachShader(Handle, frag);
        GL.DeleteShader(vert);
        GL.DeleteShader(frag);
    }

    private static int Compile(ShaderType type, string source)
    {
        int shader = GL.CreateShader(type);
        GL.ShaderSource(shader, source);
        GL.CompileShader(shader);
        GL.GetShader(shader, ShaderParameter.CompileStatus, out int ok);
        if (ok == 0) throw new Exception(type + " compile error: " + GL.GetShaderInfoLog(shader));
        return shader;
    }

    public void Use()
    {
        GL.UseProgram(Handle);
    }

    private int Loc(string name)
    {
        if (!uniforms.TryGetValue(name, out int loc))
        {
            loc = GL.GetUniformLocation(Handle, name);
            uniforms[name] = loc;
        }
        return loc;
    }

    public void SetMatrix4(string name, Matrix4 value)
    {
        GL.UniformMatrix4(Loc(name), true, ref value);
    }

    public void SetFloat(string name, float value)
    {
        GL.Uniform1(Loc(name), value);
    }

    public void Dispose()
    {
        GL.DeleteProgram(Handle);
    }
}
