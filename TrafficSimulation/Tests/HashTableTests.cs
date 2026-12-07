using TrafficSimulation.DataStructures;

namespace TrafficSimulation.Tests
{
    public class HashTableTests
    {
        public static void Run()
        {
            Console.WriteLine("HASHTABLE TESTS");

            HashTable h =
                new HashTable(20);

            h.Increment("Passed");
            h.Increment("Passed");

            Console.WriteLine(
                h.Get("Passed"));
        }
    }
}