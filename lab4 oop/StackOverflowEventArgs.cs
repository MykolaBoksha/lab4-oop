using System;

namespace lab4_oop
{
    public class StackOverflowEventArgs : EventArgs
    {
        public int Capacity { get; }
        public object PushedValue { get; }

        public StackOverflowEventArgs(int capacity, object value)
        {
            Capacity = capacity;
            PushedValue = value;
        }
    }
}
