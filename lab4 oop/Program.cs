using System;

namespace lab4_oop
{
    class Program
    {
        static void Main()
        {
            DelegateDemo.Run();

            Console.WriteLine("\n=== П.2–3. Компонент «Стек» i подiя «Переповнення» ===");

            var stack = new BoundedStack<int>(3);

            // підписка на подію
            stack.StackOverflow += OnStackOverflow;

            stack.Push(10);
            stack.Push(20);
            stack.Push(30);

            // викличе подію
            stack.Push(40);

            Console.WriteLine("\nВмiст стека:");
            while (!stack.IsEmpty())
            {
                Console.WriteLine(stack.Pop());
            }
        }

        // обробник події
        static void OnStackOverflow(object sender, StackOverflowEventArgs e)
        {
            Console.WriteLine($"[ПОДIЯ] Переповнення. Мiсткiсть={e.Capacity}, значення={e.PushedValue}");
        }
    }
}
