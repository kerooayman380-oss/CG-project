using OpenTK.Windowing.GraphicsLibraryFramework;

namespace TrafficSim;

public class Input
{
    public bool Pause;
    public bool Reset;
    public bool Night;
    public bool SpeedUp;
    public bool SpeedDown;
    public bool Exit;
    public float Wheel;

    public void Poll(KeyboardState kb, MouseState mouse)
    {
        Pause = kb.IsKeyPressed(Keys.Space);
        Reset = kb.IsKeyPressed(Keys.R);
        Night = kb.IsKeyPressed(Keys.N);
        SpeedUp = kb.IsKeyPressed(Keys.Up) || kb.IsKeyPressed(Keys.Equal) || kb.IsKeyPressed(Keys.KeyPadAdd);
        SpeedDown = kb.IsKeyPressed(Keys.Down) || kb.IsKeyPressed(Keys.Minus) || kb.IsKeyPressed(Keys.KeyPadSubtract);
        Exit = kb.IsKeyPressed(Keys.Escape);
        Wheel = mouse.ScrollDelta.Y;
    }
}
