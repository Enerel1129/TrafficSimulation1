using TrafficSimulation.Models;
using TrafficSimulation.DataStructures;
using TrafficSimulation.Statistics;

namespace TrafficSimulation.Simulation
{
    public class TrafficManager
    {
        private CircularQueue<Car> north;
        private CircularQueue<Car> south;
        private CircularQueue<Car> east;
        private CircularQueue<Car> west;

        private CircularQueue<Pedestrian> pedestrianQueue;

        private PriorityQueue emergencyQueue;

        private StatisticsManager stats;

        private TrafficLight light;

        private Random random;

        private int currentStep;

        private int nextCarId;

        private int nextPedestrianId;

        private double pNorth;
        private double pSouth;
        private double pEast;
        private double pWest;

        public TrafficManager(
            int seed,
            double pNorth,
            double pSouth,
            double pEast,
            double pWest)
        {
            north = new CircularQueue<Car>(100);
            south = new CircularQueue<Car>(100);
            east = new CircularQueue<Car>(100);
            west = new CircularQueue<Car>(100);

            pedestrianQueue =
                new CircularQueue<Pedestrian>(100);

            emergencyQueue =
                new PriorityQueue(100);

            stats =
                new StatisticsManager();

            light =
                new TrafficLight(3, 1);

            random =
                new Random(seed);

            currentStep = 0;

            nextCarId = 1;

            nextPedestrianId = 1;

            this.pNorth = pNorth;
            this.pSouth = pSouth;
            this.pEast = pEast;
            this.pWest = pWest;
        }

        public void AddPedestrian()
        {
            Pedestrian pedestrian =
                new Pedestrian(
                    nextPedestrianId++,
                    currentStep);

            pedestrianQueue.Enqueue(
                pedestrian);

            Console.WriteLine(
                $"PEDESTRIAN ARRIVED -> {pedestrian}");
        }

        private void GenerateCar(Direction dir)
        {
            bool emergency =
                random.Next(100) < 10;

            Car car =
                new Car(
                    nextCarId++,
                    dir,
                    emergency,
                    currentStep);

            if (emergency)
            {
                emergencyQueue.Insert(car);
            }
            else
            {
                switch (dir)
                {
                    case Direction.North:
                        north.Enqueue(car);
                        break;

                    case Direction.South:
                        south.Enqueue(car);
                        break;

                    case Direction.East:
                        east.Enqueue(car);
                        break;

                    case Direction.West:
                        west.Enqueue(car);
                        break;
                }
            }

            stats.CarArrived();

            Console.WriteLine(
                $"ARRIVED -> {car}");
        }

        private CircularQueue<Car>
            GetQueue(Direction direction)
        {
            switch (direction)
            {
                case Direction.North:
                    return north;

                case Direction.South:
                    return south;

                case Direction.East:
                    return east;

                default:
                    return west;
            }
        }

        public void Step()
        {
            currentStep++;

            Console.WriteLine();
            Console.WriteLine(
                $"========= STEP {currentStep} =========");

            if (random.NextDouble() < pNorth)
            {
                GenerateCar(Direction.North);
            }

            if (random.NextDouble() < pSouth)
            {
                GenerateCar(Direction.South);
            }

            if (random.NextDouble() < pEast)
            {
                GenerateCar(Direction.East);
            }

            if (random.NextDouble() < pWest)
            {
                GenerateCar(Direction.West);
            }

            if (random.Next(100) < 20)
            {
                AddPedestrian();
            }

            light.Tick();

            if (!emergencyQueue.IsEmpty())
            {
                Car emergency =
                    emergencyQueue.RemoveMax();

                int wait =
                    currentStep -
                    emergency.ArrivalStep;

                Console.WriteLine(
                    $"EMERGENCY PASSED -> {emergency}");

                Console.WriteLine(
                    $"Wait Time : {wait}");

                stats.CarPassed(wait);

                stats.EmergencyPassed();
            }
            else if (light.State ==
                     LightState.Green)
            {
                CircularQueue<Car> queue =
                    GetQueue(
                        light.ActiveDirection);

                if (!queue.IsEmpty())
                {
                    Car passed =
                        queue.Dequeue();

                    int wait =
                        currentStep -
                        passed.ArrivalStep;

                    Console.WriteLine(
                        $"PASSED -> {passed}");

                    Console.WriteLine(
                        $"Wait Time : {wait}");

                    stats.CarPassed(wait);
                }
                else
                {
                    Console.WriteLine(
                        "No vehicle in active lane.");
                }
            }
            else
            {
                Console.WriteLine(
                    "Traffic light not green.");
            }

            if (light.State == LightState.Red)
            {
                if (!pedestrianQueue.IsEmpty())
                {
                    Pedestrian pedestrian =
                        pedestrianQueue.Dequeue();

                    Console.WriteLine(
                        $"PEDESTRIAN CROSSED -> {pedestrian}");
                }
            }

            Console.WriteLine();

            Console.WriteLine(
                $"Light : {light.State}");

            Console.WriteLine(
                $"Direction : {light.ActiveDirection}");

            Console.WriteLine();

            Console.WriteLine(
                $"North : {north.Count}");

            Console.WriteLine(
                $"South : {south.Count}");

            Console.WriteLine(
                $"East : {east.Count}");

            Console.WriteLine(
                $"West : {west.Count}");

            Console.WriteLine(
                $"Pedestrians Waiting : {pedestrianQueue.Count}");
        }

        public void ShowStatistics()
        {
            stats.PrintReport();
        }
    }
}