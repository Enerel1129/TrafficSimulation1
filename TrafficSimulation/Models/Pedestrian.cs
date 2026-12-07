namespace TrafficSimulation.Models
{
    public class Pedestrian
    {
        public int Id { get; set; }

        public int ArrivalStep { get; set; }

        public Pedestrian(
            int id,
            int arrivalStep)
        {
            Id = id;
            ArrivalStep = arrivalStep;
        }

        public override string ToString()
        {
            return $"Pedestrian {Id}";
        }
    }
}