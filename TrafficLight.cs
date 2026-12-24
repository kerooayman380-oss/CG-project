namespace TrafficSim;

public enum LightState
{
    Green,
    Yellow,
    Red
}

public class TrafficLight
{
    public LightState State = LightState.Green;
    private float timer;
    private const float GreenTime = 7f;
    private const float YellowTime = 2f;
    private const float RedTime = 6f;

    public void Update(float dt)
    {
        timer += dt;
        switch (State)
        {
            case LightState.Green:
                if (timer >= GreenTime) { State = LightState.Yellow; timer = 0f; }
                break;
            case LightState.Yellow:
                if (timer >= YellowTime) { State = LightState.Red; timer = 0f; }
                break;
            case LightState.Red:
                if (timer >= RedTime) { State = LightState.Green; timer = 0f; }
                break;
        }
    }

    public void Reset()
    {
        State = LightState.Green;
        timer = 0f;
    }
}
