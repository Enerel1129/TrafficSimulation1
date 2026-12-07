namespace TrafficSimulation.DataStructures
{
    public class HashTable
    {
        private string[] keys;
        private int[] values;
        private int capacity;

        public HashTable(int capacity)
        {
            this.capacity = capacity;
            keys = new string[capacity];
            values = new int[capacity];
        }

        private int Hash(string key)
        {
            int hash = 0;

            foreach (char c in key)
            {
                hash += c;
            }

            return hash % capacity;
        }

        public void Increment(string key)
        {
            int index = Hash(key);

            while (keys[index] != null &&
                   keys[index] != key)
            {
                index = (index + 1) % capacity;
            }

            if (keys[index] == null)
            {
                keys[index] = key;
                values[index] = 0;
            }

            values[index]++;
        }

        public int Get(string key)
        {
            int index = Hash(key);

            while (keys[index] != null)
            {
                if (keys[index] == key)
                {
                    return values[index];
                }

                index = (index + 1) % capacity;
            }

            return 0;
        }

        public void Print()
        {
            for (int i = 0; i < capacity; i++)
            {
                if (keys[i] != null)
                {
                    Console.WriteLine(
                        $"{keys[i]} : {values[i]}");
                }
            }
        }
    }
}