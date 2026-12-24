using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Mathematics;
using System;

namespace TrafficSim;

public static class Program
{
    public static void Main()
    {
        var nws = new NativeWindowSettings()
        {
            ClientSize = new Vector2i(800, 600),
            Title = "Traffic Sim",
            APIVersion = new Version(3, 3),
            Profile = ContextProfile.Core,
            Flags = ContextFlags.ForwardCompatible
        };
        using var window = new MainWindow(GameWindowSettings.Default, nws);
        window.Run();
    }
}
