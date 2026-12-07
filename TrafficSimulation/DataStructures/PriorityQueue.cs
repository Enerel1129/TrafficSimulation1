using TrafficSimulation.Models;

namespace TrafficSimulation.DataStructures
{
    public class PriorityQueue
    {
        private Car[] heap;

        private int size;

        public PriorityQueue(int capacity)
        {
            heap = new Car[capacity];
            size = 0;
        }

        public bool IsEmpty()
        {
            return size == 0;
        }

        private void Swap(int a, int b)
        {
            Car temp = heap[a];
            heap[a] = heap[b];
            heap[b] = temp;
        }

        public void Insert(Car car)
        {
            heap[size] = car;

            int current = size;

            size++;

            while (current > 0)
            {
                int parent = (current - 1) / 2;

                if (!heap[current].IsEmergency)
                    break;

                if (heap[parent].IsEmergency)
                    break;

                Swap(current, parent);

                current = parent;
            }
        }

        public Car RemoveMax()
        {
            if (size == 0)
                return null;

            Car root = heap[0];

            heap[0] = heap[size - 1];

            size--;

            Heapify(0);

            return root;
        }

        private void Heapify(int index)
        {
            while (true)
            {
                int left = index * 2 + 1;
                int right = index * 2 + 2;

                int largest = index;

                if (left < size &&
                    heap[left].IsEmergency)
                {
                    largest = left;
                }

                if (right < size &&
                    heap[right].IsEmergency)
                {
                    largest = right;
                }

                if (largest == index)
                    break;

                Swap(index, largest);

                index = largest;
            }
        }
    }
}