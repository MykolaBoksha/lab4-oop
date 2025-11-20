using System;

namespace lab4_oop
{
    public delegate int CharSearchDelegate(string text, char c);

    public static class DelegateDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== П.1. Делегати ===");

            string text = "Hello world!";
            char target = 'o';

            // лямбда-вираз
            CharSearchDelegate lambda = (str, ch) =>
            {
                for (int i = 0; i < str.Length; i++)
                    if (str[i] == ch) return i + 1;
                return -1;
            };

            // анонімний метод
            CharSearchDelegate anon = delegate (string str, char ch)
            {
                for (int i = 0; i < str.Length; i++)
                    if (str[i] == ch) return i + 1;
                return -1;
            };

            Console.WriteLine($"Лямбда: '{target}' → {lambda(text, target)}");
            Console.WriteLine($"Анонімний метод: '{target}' → {anon(text, target)}");
        }
    }
}
