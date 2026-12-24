using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using System.IO;
using System;

namespace TrafficSim;

public class MainWindow : GameWindow
{
    private Shader shader;
    private Scene scene;
    private readonly Input input = new Input();
    private float titleTimer;

    public MainWindow(GameWindowSettings gws, NativeWindowSettings nws) : base(gws, nws)
    {
    }

    protected override void OnLoad()
    {
        base.OnLoad();
        GL.Enable(EnableCap.Blend);
        GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
        GL.PointSize(2f);
        string dir = Path.Combine(AppContext.BaseDirectory, "Shaders");
        shader = new Shader(Path.Combine(dir, "shader.vert"), Path.Combine(dir, "shader.frag"));
        scene = new Scene(shader, 800, 600);
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);
        input.Poll(KeyboardState, MouseState);
        if (input.Exit) Close();
        scene.HandleInput(input);
        scene.Update((float)args.Time);
        titleTimer += (float)args.Time;
        if (titleTimer > 0.25f)
        {
            titleTimer = 0f;
            Title = scene.StatusText;
        }
    }

    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);
        scene.Draw();
        SwapBuffers();
    }

    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);
        GL.Viewport(0, 0, e.Width, e.Height);
    }

    protected override void OnUnload()
    {
        scene.Dispose();
        shader.Dispose();
        base.OnUnload();
    }
}
