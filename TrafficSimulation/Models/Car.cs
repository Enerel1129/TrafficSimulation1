namespace TrafficSimulation.Models
{
    public class Car
    {
        public int Id { get; set; }

        public Direction Direction { get; set; }

        public bool IsEmergency { get; set; }

        public int ArrivalStep { get; set; }

        public Car(
            int id,
            Direction direction,
            bool isEmergency,
            int arrivalStep)
        {
            Id = id;
            Direction = direction;
            IsEmergency = isEmergency;
            ArrivalStep = arrivalStep;
        }

        public override string ToString()
        {
            return $"Car {Id} [{Direction}] " +
                   (IsEmergency ? "[EMERGENCY]" : "");
        }
    }
}