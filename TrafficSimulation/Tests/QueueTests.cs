using TrafficSimulation.DataStructures;

namespace TrafficSimulation.Tests
{
    public class QueueTests
    {
        public static void Run()
        {
            Console.WriteLine("QUEUE TESTS");

            CircularQueue<int> q =
                new CircularQueue<int>(5);

            q.Enqueue(10);
            q.Enqueue(20);

            Console.WriteLine(
                q.Dequeue());

            q.Enqueue(30);

            Console.WriteLine(
                q.Peek());

            Console.WriteLine(
                q.Count);
        }
    }
}