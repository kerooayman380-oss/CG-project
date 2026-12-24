using System.Collections.Generic;
using OpenTK.Mathematics;

namespace TrafficSim;

public static class Shapes
{
    public static void DdaLine(VertexList v, int x1, int y1, int x2, int y2, Vector3 color)
    {
        foreach (var (x, y) in Algorithms.Dda(x1, y1, x2, y2)) v.Add(x, y, color);
    }

    public static void Line(VertexList v, int x1, int y1, int x2, int y2, Vector3 color)
    {
        foreach (var (x, y) in Algorithms.Bresenham(x1, y1, x2, y2)) v.Add(x, y, color);
    }

    public static void Circle(VertexList v, int xc, int yc, int r, Vector3 color)
    {
        foreach (var (x, y) in Algorithms.MidpointCircle(xc, yc, r)) v.Add(x, y, color);
    }

    public static void FilledCircle(VertexList v, int xc, int yc, int r, Vector3 color)
    {
        var set = new HashSet<(int, int)>();
        foreach (var (x, y) in Algorithms.CircleOctant(r))
        {
            AddRow(set, xc - x, xc + x, yc + y);
            AddRow(set, xc - x, xc + x, yc - y);
            AddRow(set, xc - y, xc + y, yc + x);
            AddRow(set, xc - y, xc + y, yc - x);
        }
        foreach (var (x, y) in set) v.Add(x, y, color);
    }

    public static void Ellipse(VertexList v, int xc, int yc, int a, int b, Vector3 color)
    {
        foreach (var (x, y) in Algorithms.MidpointEllipse(xc, yc, a, b)) v.Add(x, y, color);
    }

    public static void FilledEllipse(VertexList v, int xc, int yc, int a, int b, Vector3 color)
    {
        var set = new HashSet<(int, int)>();
        foreach (var (x, y) in Algorithms.EllipseQuadrant(a, b))
        {
            AddRow(set, xc - x, xc + x, yc + y);
            AddRow(set, xc - x, xc + x, yc - y);
        }
        foreach (var (x, y) in set) v.Add(x, y, color);
    }

    public static void Rect(VertexList v, float x1, float y1, float x2, float y2, Vector3 color)
    {
        v.Add(x1, y1, color);
        v.Add(x2, y1, color);
        v.Add(x2, y2, color);
        v.Add(x1, y1, color);
        v.Add(x2, y2, color);
        v.Add(x1, y2, color);
    }

    private static void AddRow(HashSet<(int, int)> set, int xa, int xb, int y)
    {
        foreach (var p in Algorithms.Bresenham(xa, y, xb, y)) set.Add(p);
    }
}
