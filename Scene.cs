using System;
using System.Collections.Generic;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace TrafficSim;

public class Scene : IDisposable
{
    private readonly Shader shader;
    private readonly Matrix4 projection;
    private readonly Mesh grass, sidewalk, road, centerLine, edgeLines, stopLines, crosswalk, buildings, pole, housing, housingOutline;
    private readonly Mesh lampRed, lampYellow, lampGreen;
    private readonly Mesh sunDisc, sunRays;
    private readonly Mesh cloud;
    private readonly List<Car> cars = new List<Car>();
    private readonly TrafficLight light = new TrafficLight();

    private readonly float[] cloudX = { 150f, 520f };
    private readonly float[] cloudY = { 540f, 495f };
    private readonly float[] cloudSpeed = { 18f, 32f };

    private float time;
    private bool paused;
    private bool night;
    private float speedMul = 1f;

    public float Brightness => night ? 0.35f : 1f;

    public string StatusText =>
        $"Traffic Sim | Light: {light.State} | Speed x{speedMul:0.00} | {(paused ? "PAUSED" : "Running")} | {(night ? "Night" : "Day")}";

    public Scene(Shader shader, int width, int height)
    {
        this.shader = shader;
        projection = Matrix4.CreateOrthographicOffCenter(0f, width, 0f, height, -1f, 1f);

        var v = new VertexList();
        Shapes.Rect(v, 0f, 0f, 800f, 150f, new Vector3(0.3f, 0.65f, 0.3f));
        grass = v.ToMesh(PrimitiveType.Triangles);

        v = new VertexList();
        Shapes.Rect(v, 0f, 330f, 800f, 360f, new Vector3(0.75f, 0.75f, 0.75f));
        sidewalk = v.ToMesh(PrimitiveType.Triangles);

        v = new VertexList();
        var asphalt = new Vector3(0.25f, 0.25f, 0.28f);
        v.Add(0f, 150f, asphalt);
        v.Add(0f, 330f, asphalt);
        v.Add(800f, 150f, asphalt);
        v.Add(800f, 330f, asphalt);
        road = v.ToMesh(PrimitiveType.TriangleStrip);

        v = new VertexList();
        for (int x = 0; x < 800; x += 50)
            Shapes.DdaLine(v, x, 240, x + 30, 240, new Vector3(1f, 1f, 1f));
        centerLine = v.ToMesh(PrimitiveType.Points);

        v = new VertexList();
        Shapes.Line(v, 0, 153, 799, 153, new Vector3(1f, 1f, 1f));
        Shapes.Line(v, 0, 327, 799, 327, new Vector3(1f, 1f, 1f));
        edgeLines = v.ToMesh(PrimitiveType.Points);

        v = new VertexList();
        Shapes.Line(v, 350, 156, 350, 236, new Vector3(1f, 1f, 1f));
        Shapes.Line(v, 351, 156, 351, 236, new Vector3(1f, 1f, 1f));
        Shapes.Line(v, 450, 244, 450, 324, new Vector3(1f, 1f, 1f));
        Shapes.Line(v, 451, 244, 451, 324, new Vector3(1f, 1f, 1f));
        stopLines = v.ToMesh(PrimitiveType.Points);

        v = new VertexList();
        for (int y = 158; y + 12 <= 326; y += 24)
            Shapes.Rect(v, 365f, y, 435f, y + 12f, new Vector3(0.95f, 0.95f, 0.95f));
        crosswalk = v.ToMesh(PrimitiveType.Triangles);

        v = new VertexList();
        Shapes.Rect(v, 60f, 360f, 160f, 470f, new Vector3(0.55f, 0.45f, 0.4f));
        v.Add(60f, 470f, new Vector3(0.7f, 0.25f, 0.2f));
        v.Add(160f, 470f, new Vector3(0.7f, 0.25f, 0.2f));
        v.Add(110f, 505f, new Vector3(0.7f, 0.25f, 0.2f));
        Shapes.Rect(v, 500f, 360f, 620f, 430f, new Vector3(0.45f, 0.5f, 0.6f));
        Shapes.Rect(v, 230f, 360f, 320f, 520f, new Vector3(0.6f, 0.55f, 0.5f));
        buildings = v.ToMesh(PrimitiveType.Triangles);

        v = new VertexList();
        Shapes.Rect(v, 397f, 330f, 403f, 350f, new Vector3(0.2f, 0.2f, 0.2f));
        pole = v.ToMesh(PrimitiveType.Triangles);

        v = new VertexList();
        Shapes.Rect(v, 380f, 345f, 420f, 460f, new Vector3(0.12f, 0.12f, 0.12f));
        housing = v.ToMesh(PrimitiveType.Triangles);

        v = new VertexList();
        var frame = new Vector3(0.6f, 0.6f, 0.6f);
        v.Add(380f, 345f, frame);
        v.Add(420f, 345f, frame);
        v.Add(420f, 460f, frame);
        v.Add(380f, 460f, frame);
        housingOutline = v.ToMesh(PrimitiveType.LineLoop);

        v = new VertexList();
        Shapes.FilledCircle(v, 0, 0, 11, new Vector3(0.95f, 0.1f, 0.1f));
        lampRed = v.ToMesh(PrimitiveType.Points);
        v = new VertexList();
        Shapes.FilledCircle(v, 0, 0, 11, new Vector3(1f, 0.85f, 0.1f));
        lampYellow = v.ToMesh(PrimitiveType.Points);
        v = new VertexList();
        Shapes.FilledCircle(v, 0, 0, 11, new Vector3(0.1f, 0.9f, 0.2f));
        lampGreen = v.ToMesh(PrimitiveType.Points);

        v = new VertexList();
        var sunColor = new Vector3(1f, 0.85f, 0.15f);
        v.Add(0f, 0f, sunColor);
        for (int i = 0; i <= 24; i++)
        {
            float a = i * MathF.PI * 2f / 24f;
            v.Add(MathF.Cos(a) * 32f, MathF.Sin(a) * 32f, sunColor);
        }
        sunDisc = v.ToMesh(PrimitiveType.TriangleFan);

        v = new VertexList();
        for (int i = 0; i < 12; i++)
        {
            float a = i * MathF.PI * 2f / 12f;
            int x1 = (int)MathF.Round(MathF.Cos(a) * 40f);
            int y1 = (int)MathF.Round(MathF.Sin(a) * 40f);
            int x2 = (int)MathF.Round(MathF.Cos(a) * 56f);
            int y2 = (int)MathF.Round(MathF.Sin(a) * 56f);
            Shapes.DdaLine(v, x1, y1, x2, y2, sunColor);
        }
        sunRays = v.ToMesh(PrimitiveType.Points);

        v = new VertexList();
        var white = new Vector3(0.96f, 0.96f, 0.98f);
        Shapes.FilledEllipse(v, 0, 0, 48, 18, white);
        Shapes.FilledEllipse(v, -30, -4, 30, 12, white);
        Shapes.FilledEllipse(v, 32, -3, 34, 13, white);
        cloud = v.ToMesh(PrimitiveType.Points);

        cars.Add(new Car(100f, 205f, +1, 130f, 350f, new Vector3(0.85f, 0.15f, 0.15f)));
        cars.Add(new Car(-250f, 205f, +1, 100f, 350f, new Vector3(0.15f, 0.3f, 0.85f)));
        cars.Add(new Car(700f, 285f, -1, 115f, 450f, new Vector3(0.1f, 0.6f, 0.25f)));
    }

    public void HandleInput(Input input)
    {
        if (input.Pause) paused = !paused;
        if (input.Reset) ResetScene();
        if (input.Night) night = !night;
        if (input.SpeedUp) speedMul = MathF.Min(3f, speedMul + 0.25f);
        if (input.SpeedDown) speedMul = MathF.Max(0.25f, speedMul - 0.25f);
        if (input.Wheel != 0f) speedMul = Math.Clamp(speedMul + input.Wheel * 0.1f, 0.25f, 3f);
    }

    private void ResetScene()
    {
        time = 0f;
        speedMul = 1f;
        night = false;
        paused = false;
        light.Reset();
        foreach (var c in cars) c.Reset();
        cloudX[0] = 150f;
        cloudX[1] = 520f;
    }

    private Car FindLeader(Car me)
    {
        Car best = null;
        float bestD = float.MaxValue;
        foreach (var o in cars)
        {
            if (o == me || o.Dir != me.Dir) continue;
            float d = (o.X - me.X) * me.Dir;
            if (d > 0f && d < bestD) { bestD = d; best = o; }
        }
        return best;
    }

    public void Update(float dt)
    {
        if (paused) return;
        time += dt;
        light.Update(dt);
        foreach (var c in cars) c.Update(dt, speedMul, light, FindLeader(c));
        for (int i = 0; i < 2; i++)
        {
            cloudX[i] += cloudSpeed[i] * dt;
            if (cloudX[i] > 900f) cloudX[i] = -100f;
        }
    }

    public void Draw(Mesh mesh, Matrix4 model, float brightness, float alpha = 1f)
    {
        shader.SetMatrix4("uModel", model);
        shader.SetFloat("uBrightness", brightness);
        shader.SetFloat("uAlpha", alpha);
        mesh.Draw();
    }

    public void Draw()
    {
        GL.ClearColor(night ? new Color4(0.02f, 0.03f, 0.12f, 1f) : new Color4(0.53f, 0.81f, 0.92f, 1f));
        GL.Clear(ClearBufferMask.ColorBufferBit);
        shader.Use();
        shader.SetMatrix4("uProjection", projection);
        Matrix4 I = Matrix4.Identity;
        float b = Brightness;

        float pulse = 1f + 0.1f * MathF.Sin(time * 2f);
        Matrix4 sun = Matrix4.CreateScale(pulse, pulse, 1f) * Matrix4.CreateRotationZ(time * 0.4f) * Matrix4.CreateTranslation(680f, 520f, 0f);
        float sunB = night ? 0.5f : 1f;
        Draw(sunDisc, sun, sunB);
        Draw(sunRays, sun, sunB);

        for (int i = 0; i < 2; i++)
        {
            float k = 0.15f * MathF.Sin(time * 0.8f + i * 2f);
            Matrix4 shear = new Matrix4(1f, 0f, 0f, 0f,
                                        k, 1f, 0f, 0f,
                                        0f, 0f, 1f, 0f,
                                        0f, 0f, 0f, 1f);
            Matrix4 m = shear * Matrix4.CreateTranslation(cloudX[i], cloudY[i], 0f);
            Draw(cloud, m, b);
        }

        Draw(buildings, I, b);
        Draw(grass, I, b);
        Draw(sidewalk, I, b);
        Draw(road, I, b);
        Draw(centerLine, I, b);
        Draw(edgeLines, I, b);
        Draw(crosswalk, I, b);
        Draw(stopLines, I, b);

        Draw(pole, I, b);
        Draw(housing, I, b);
        Draw(housingOutline, I, b);
        float rB = light.State == LightState.Red ? 1f : 0.2f;
        float yB = light.State == LightState.Yellow ? 1f : 0.2f;
        float gB = light.State == LightState.Green ? 1f : 0.2f;
        Draw(lampRed, Matrix4.CreateTranslation(400f, 432f, 0f), rB);
        Draw(lampYellow, Matrix4.CreateTranslation(400f, 402f, 0f), yB);
        Draw(lampGreen, Matrix4.CreateTranslation(400f, 372f, 0f), gB);

        foreach (var c in cars) c.Draw(this, night);
    }

    public void Dispose()
    {
        grass.Dispose();
        sidewalk.Dispose();
        road.Dispose();
        centerLine.Dispose();
        edgeLines.Dispose();
        stopLines.Dispose();
        crosswalk.Dispose();
        buildings.Dispose();
        pole.Dispose();
        housing.Dispose();
        housingOutline.Dispose();
        lampRed.Dispose();
        lampYellow.Dispose();
        lampGreen.Dispose();
        sunDisc.Dispose();
        sunRays.Dispose();
        cloud.Dispose();
        foreach (var c in cars) c.Dispose();
    }
}
