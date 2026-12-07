using TrafficSimulation.Models;
using TrafficSimulation.DataStructures;

namespace TrafficSimulation.Tests
{
    public class HeapTests
    {
        public static void Run()
        {
            Console.WriteLine("HEAP TESTS");

            PriorityQueue pq =
                new PriorityQueue(10);

            pq.Insert(
                new Car(
                    1,
                    Direction.North,
                    true,
                    0));

            Car car =
                pq.RemoveMax();

            Console.WriteLine(
                car.Id);
        }
    }
}