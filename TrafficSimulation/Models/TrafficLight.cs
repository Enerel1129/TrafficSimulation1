namespace TrafficSimulation.Models
{
    public class TrafficLight
    {
        public Direction ActiveDirection { get; private set; }

        public LightState State { get; private set; }

        private int timer;
        private int greenDuration;
        private int yellowDuration;

        public TrafficLight(
            int greenDuration = 3,
            int yellowDuration = 1)
        {
            this.greenDuration = greenDuration;
            this.yellowDuration = yellowDuration;

            State = LightState.Green;
            ActiveDirection = Direction.North;
            timer = 0;
        }

        public void Tick()
{
    timer++;

    if (State == LightState.Green &&
        timer >= greenDuration)
    {
        State = LightState.Yellow;
        timer = 0;
    }
    else if (State == LightState.Yellow &&
             timer >= yellowDuration)
    {
        State = LightState.Red;
        timer = 0;
    }
    else if (State == LightState.Red &&
             timer >= greenDuration)
    {
        State = LightState.Green;
        timer = 0;

        ActiveDirection =
            (Direction)(((int)ActiveDirection + 1) % 4);
    }
}

        public void SetDurations(
            int green,
            int yellow)
        {
            greenDuration = green;
            yellowDuration = yellow;
        }
    }
}