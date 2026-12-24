using System;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace TrafficSim;

public class Car : IDisposable
{
    public const float Length = 100f;
    public const float WheelRadius = 11f;
    private const float Accel = 100f;
    private const float Decel = 160f;

    public float X;
    public readonly float LaneY;
    public readonly int Dir;
    public readonly float BaseSpeed;
    public float Speed;
    public float WheelAngle;
    private readonly float stopX;
    private readonly float startX;

    private readonly Mesh shadow, body, cabin, window, outline, wheel, headlight, beam;

    public Car(float x, float laneY, int dir, float baseSpeed, float stopX, Vector3 color)
    {
        startX = x;
        X = x;
        LaneY = laneY;
        Dir = dir;
        BaseSpeed = baseSpeed;
        Speed = baseSpeed;
        this.stopX = stopX;

        var vs = new VertexList();
        Shapes.FilledEllipse(vs, 0, -24, 52, 6, new Vector3(0f, 0f, 0f));
        shadow = vs.ToMesh(PrimitiveType.Points);

        var vb = new VertexList();
        Shapes.Rect(vb, -50f, -10f, 50f, 15f, color);
        body = vb.ToMesh(PrimitiveType.Triangles);

        var vc = new VertexList();
        vc.Add(-28f, 15f, color * 0.85f);
        vc.Add(22f, 15f, color * 0.85f);
        vc.Add(12f, 38f, color * 0.85f);
        vc.Add(-18f, 38f, color * 0.85f);
        cabin = vc.ToMesh(PrimitiveType.TriangleFan);

        var vw = new VertexList();
        var glass = new Vector3(0.7f, 0.88f, 0.95f);
        vw.Add(-24f, 16f, glass);
        vw.Add(18f, 16f, glass);
        vw.Add(10f, 34f, glass);
        vw.Add(-14f, 34f, glass);
        window = vw.ToMesh(PrimitiveType.TriangleFan);

        var vo = new VertexList();
        var dark = new Vector3(0.05f, 0.05f, 0.05f);
        vo.Add(-50f, -10f, dark);
        vo.Add(50f, -10f, dark);
        vo.Add(50f, 15f, dark);
        vo.Add(-50f, 15f, dark);
        outline = vo.ToMesh(PrimitiveType.LineLoop);

        var vwh = new VertexList();
        Shapes.FilledCircle(vwh, 0, 0, 11, new Vector3(0.08f, 0.08f, 0.08f));
        Shapes.Circle(vwh, 0, 0, 7, new Vector3(0.8f, 0.8f, 0.8f));
        var spoke = new Vector3(0.8f, 0.8f, 0.8f);
        Shapes.Line(vwh, -7, 0, 7, 0, spoke);
        Shapes.Line(vwh, 0, -7, 0, 7, spoke);
        Shapes.Line(vwh, -5, -5, 5, 5, spoke);
        Shapes.Line(vwh, -5, 5, 5, -5, spoke);
        wheel = vwh.ToMesh(PrimitiveType.Points);

        var vh = new VertexList();
        var yellow = new Vector3(1f, 0.9f, 0.3f);
        vh.Add(50f, 5f, yellow);
        vh.Add(45f, 0f, yellow);
        vh.Add(55f, 0f, yellow);
        vh.Add(55f, 10f, yellow);
        vh.Add(45f, 10f, yellow);
        vh.Add(45f, 0f, yellow);
        headlight = vh.ToMesh(PrimitiveType.TriangleFan);

        var vbm = new VertexList();
        var pale = new Vector3(1f, 1f, 0.7f);
        vbm.Add(55f, 5f, pale);
        vbm.Add(150f, 25f, pale);
        vbm.Add(150f, -15f, pale);
        beam = vbm.ToMesh(PrimitiveType.TriangleFan);
    }

    public float FrontX => X + Dir * Length / 2f;

    public void Update(float dt, float speedMul, TrafficLight light, Car leader)
    {
        float target = BaseSpeed * speedMul;
        float dec = Decel * MathF.Max(1f, speedMul);

        float distToStop = Dir > 0 ? stopX - FrontX : FrontX - stopX;
        if (light.State != LightState.Green && distToStop >= -2f)
        {
            bool cantStop = Speed * Speed / (4f * dec) > distToStop;
            bool runYellow = light.State == LightState.Yellow && cantStop;
            if (!runYellow)
            {
                float vStop = MathF.Sqrt(2f * dec * MathF.Max(distToStop, 0f));
                target = MathF.Min(target, vStop);
            }
        }

        if (leader != null)
        {
            float gap = (leader.X - X) * Dir - Length - 20f;
            float vGap = MathF.Sqrt(2f * dec * MathF.Max(gap, 0f));
            target = MathF.Min(target, vGap);
        }

        if (target > Speed) Speed = MathF.Min(target, Speed + Accel * dt);
        else Speed = MathF.Max(target, Speed - dec * 2f * dt);

        X += Dir * Speed * dt;
        WheelAngle -= Speed * dt / WheelRadius;

        if (Dir > 0 && X > 860f) X = -60f;
        if (Dir < 0 && X < -60f) X = 860f;
    }

    public void Reset()
    {
        X = startX;
        Speed = BaseSpeed;
        WheelAngle = 0f;
    }

    public void Draw(Scene s, bool night)
    {
        Matrix4 car = Matrix4.CreateScale(Dir, 1f, 1f) * Matrix4.CreateTranslation(X, LaneY, 0f);
        s.Draw(shadow, car, s.Brightness, 0.3f);
        s.Draw(body, car, s.Brightness);
        s.Draw(cabin, car, s.Brightness);
        s.Draw(window, car, s.Brightness);
        s.Draw(outline, car, s.Brightness);
        foreach (float wx in new[] { -30f, 30f })
        {
            Matrix4 w = Matrix4.CreateRotationZ(WheelAngle) * Matrix4.CreateTranslation(wx, -10f, 0f) * car;
            s.Draw(wheel, w, s.Brightness);
        }
        s.Draw(headlight, car, 1f);
        if (night) s.Draw(beam, car, 1f, 0.35f);
    }

    public void Dispose()
    {
        shadow.Dispose();
        body.Dispose();
        cabin.Dispose();
        window.Dispose();
        outline.Dispose();
        wheel.Dispose();
        headlight.Dispose();
        beam.Dispose();
    }
}
