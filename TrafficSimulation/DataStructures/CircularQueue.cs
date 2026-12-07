namespace TrafficSimulation.DataStructures
{
    public class CircularQueue<T>
    {
        private T[] items;

        private int front;

        private int rear;

        private int count;

        public CircularQueue(int capacity)
        {
            items = new T[capacity];
            front = 0;
            rear = -1;
            count = 0;
        }

        public int Count
        {
            get { return count; }
        }

        public bool IsEmpty()
        {
            return count == 0;
        }

        public bool IsFull()
        {
            return count == items.Length;
        }

        public void Enqueue(T item)
        {
            if (IsFull())
                return;

            rear = (rear + 1) % items.Length;

            items[rear] = item;

            count++;
        }

        public T Dequeue()
        {
            if (IsEmpty())
                return default(T);

            T value = items[front];

            front = (front + 1) % items.Length;

            count--;

            return value;
        }

        public T Peek()
        {
            if (IsEmpty())
                return default(T);

            return items[front];
        }
    }
}