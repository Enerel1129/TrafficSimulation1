using TrafficSimulation.DataStructures;

namespace TrafficSimulation.Statistics
{
    public class StatisticsManager
    {
        private HashTable table;

        private int totalWait;
        private int passedCars;

        public StatisticsManager()
        {
            table = new HashTable(50);
        }

        public void CarArrived()
        {
            table.Increment("Arrived");
        }

        public void CarPassed(int waitTime)
        {
            table.Increment("Passed");

            passedCars++;

            totalWait += waitTime;
        }

        public void EmergencyPassed()
        {
            table.Increment("Emergency");
        }

        public void PrintReport()
        {
            Console.WriteLine();
            Console.WriteLine("===== REPORT =====");

            table.Print();

            Console.WriteLine();

            if (passedCars > 0)
            {
                Console.WriteLine(
                    $"Average Wait Time : {(double)totalWait / passedCars:F2}");
            }

            Console.WriteLine("==================");
        }
    }
}