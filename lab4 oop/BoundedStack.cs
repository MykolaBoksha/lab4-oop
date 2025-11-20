using System;

namespace lab4_oop
{
    public class BoundedStack<T>
    {
        private readonly T[] items;
        private int count;

        public int Capacity { get; }

        public event EventHandler<StackOverflowEventArgs> StackOverflow;

        public BoundedStack(int capacity)
        {
            Capacity = capacity;
            items = new T[capacity];
            count = 0;
        }

        public void Push(T item)
        {
            if (count >= Capacity)
            {
                StackOverflow?.Invoke(this, new StackOverflowEventArgs(Capacity, item));
                return;
            }

            items[count++] = item;
        }

        public T Pop()
        {
            if (count == 0)
                throw new InvalidOperationException("Стек порожнiй");

            return items[--count];
        }

        public bool IsEmpty() => count == 0;
        public bool IsFull() => count == Capacity;
    }
}
