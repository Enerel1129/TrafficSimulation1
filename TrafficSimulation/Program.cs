using TrafficSimulation.Simulation;
using TrafficSimulation.Tests;
namespace TrafficSimulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Seed : ");

            int seed =
                int.Parse(Console.ReadLine());

            Console.Write("North probability (0-1): ");
            double pNorth =
                double.Parse(Console.ReadLine());

            Console.Write("South probability (0-1): ");
            double pSouth =
                double.Parse(Console.ReadLine());

            Console.Write("East probability (0-1): ");
            double pEast =
                double.Parse(Console.ReadLine());

            Console.Write("West probability (0-1): ");
            double pWest =
                double.Parse(Console.ReadLine());

            TrafficManager manager =
                new TrafficManager(
                    seed,
                    pNorth,
                    pSouth,
                    pEast,
                    pWest);

            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("1. Next Step");
                Console.WriteLine("2. Run 10 Steps");
                Console.WriteLine("3. Statistics");
                Console.WriteLine("4. Restart");
                Console.WriteLine("5. Exit");
                Console.WriteLine("6. Run Tests");

                Console.Write("Choice : ");

                string choice =
                    Console.ReadLine();

                switch (choice)
                {
                    case "1":

                        manager.Step();
                        break;

                    case "2":

                        for (int i = 0; i < 10; i++)
                        {
                            manager.Step();
                        }

                        break;

                    case "3":

                        manager.ShowStatistics();
                        break;

                    case "4":

                        manager =
                            new TrafficManager(
                                seed,
                                pNorth,
                                pSouth,
                                pEast,
                                pWest);

                        Console.WriteLine(
                            "Simulation Restarted.");

                        break;

                    case "5":

                        running = false;
                        break;
                        
                    case "6":

                        QueueTests.Run();

                        HeapTests.Run();

                        HashTableTests.Run();

                        break;
                }
            }
        }
    }
}