using System;
using System.Collections.Generic;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace TrafficSim;

public class VertexList
{
    public readonly List<float> Data = new List<float>();

    public void Add(float x, float y, Vector3 color)
    {
        Data.Add(x);
        Data.Add(y);
        Data.Add(color.X);
        Data.Add(color.Y);
        Data.Add(color.Z);
    }

    public Mesh ToMesh(PrimitiveType type)
    {
        return new Mesh(Data.ToArray(), type);
    }
}

public class Mesh : IDisposable
{
    private readonly int vao;
    private readonly int vbo;
    private readonly int count;
    private readonly PrimitiveType type;

    public Mesh(float[] data, PrimitiveType type)
    {
        this.type = type;
        count = data.Length / 5;
        vao = GL.GenVertexArray();
        vbo = GL.GenBuffer();
        GL.BindVertexArray(vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, data.Length * sizeof(float), data, BufferUsageHint.StaticDraw);
        GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, 5 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);
        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 5 * sizeof(float), 2 * sizeof(float));
        GL.EnableVertexAttribArray(1);
    }

    public void Draw()
    {
        if (count == 0) return;
        GL.BindVertexArray(vao);
        GL.DrawArrays(type, 0, count);
    }

    public void Dispose()
    {
        GL.DeleteBuffer(vbo);
        GL.DeleteVertexArray(vao);
    }
}
