using System;
using System.Collections.Generic;

namespace TrafficSim;

public static class Algorithms
{
    public static List<(int x, int y)> Dda(int x1, int y1, int x2, int y2)
    {
        var pts = new List<(int x, int y)>();
        int dx = x2 - x1;
        int dy = y2 - y1;
        int steps = Math.Max(Math.Abs(dx), Math.Abs(dy));
        if (steps == 0) { pts.Add((x1, y1)); return pts; }
        float xInc = dx / (float)steps;
        float yInc = dy / (float)steps;
        float x = x1;
        float y = y1;
        for (int i = 0; i <= steps; i++)
        {
            pts.Add(((int)MathF.Round(x), (int)MathF.Round(y)));
            x += xInc;
            y += yInc;
        }
        return pts;
    }

    public static List<(int x, int y)> Bresenham(int x1, int y1, int x2, int y2)
    {
        var pts = new List<(int x, int y)>();
        int dx = Math.Abs(x2 - x1);
        int dy = Math.Abs(y2 - y1);
        int xInc = Math.Sign(x2 - x1);
        int yInc = Math.Sign(y2 - y1);
        int x = x1;
        int y = y1;
        if (dx > dy)
        {
            int p = 2 * dy - dx;
            for (int i = 0; i < dx; i++)
            {
                pts.Add((x, y));
                if (p < 0) p += 2 * dy;
                else { p += 2 * (dy - dx); y += yInc; }
                x += xInc;
            }
        }
        else
        {
            int p = 2 * dx - dy;
            for (int i = 0; i < dy; i++)
            {
                pts.Add((x, y));
                if (p < 0) p += 2 * dx;
                else { p += 2 * (dx - dy); x += xInc; }
                y += yInc;
            }
        }
        pts.Add((x2, y2));
        return pts;
    }

    public static List<(int x, int y)> CircleOctant(int r)
    {
        var pts = new List<(int x, int y)>();
        int x = r;
        int y = 0;
        int p = 1 - r;
        while (x >= y)
        {
            pts.Add((x, y));
            y++;
            if (p >= 0) { x--; p += 2 * (y - x) + 5; }
            else p += 2 * y + 3;
        }
        return pts;
    }

    public static List<(int x, int y)> MidpointCircle(int xc, int yc, int r)
    {
        var pts = new List<(int x, int y)>();
        foreach (var (x, y) in CircleOctant(r))
        {
            pts.Add((xc + x, yc + y));
            pts.Add((xc - x, yc + y));
            pts.Add((xc - x, yc - y));
            pts.Add((xc + x, yc - y));
            pts.Add((xc + y, yc + x));
            pts.Add((xc - y, yc + x));
            pts.Add((xc - y, yc - x));
            pts.Add((xc + y, yc - x));
        }
        return pts;
    }

    public static List<(int x, int y)> EllipseQuadrant(int a, int b)
    {
        var pts = new List<(int x, int y)>();
        int x = 0;
        int y = b;
        double a2 = (double)a * a;
        double b2 = (double)b * b;
        double p = b2 - a2 * b + a2 / 4.0;
        while (b2 * x < a2 * y)
        {
            pts.Add((x, y));
            x++;
            if (p < 0) p += 2 * b2 * x + b2;
            else { y--; p += 2 * b2 * x - 2 * a2 * y + b2; }
        }
        double q = b2 * (x + 0.5) * (x + 0.5) + a2 * (y - 1.0) * (y - 1.0) - a2 * b2;
        while (y >= 0)
        {
            pts.Add((x, y));
            y--;
            if (q < 0) { x++; q += 2 * b2 * x - 2 * a2 * y + a2; }
            else q += -2 * a2 * y + a2;
        }
        return pts;
    }

    public static List<(int x, int y)> MidpointEllipse(int xc, int yc, int a, int b)
    {
        var pts = new List<(int x, int y)>();
        foreach (var (x, y) in EllipseQuadrant(a, b))
        {
            pts.Add((xc + x, yc + y));
            pts.Add((xc - x, yc + y));
            pts.Add((xc - x, yc - y));
            pts.Add((xc + x, yc - y));
        }
        return pts;
    }
}
