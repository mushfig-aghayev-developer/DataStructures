using System;
using System.Collections.Generic;

namespace DataStructures.QueueStack
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("====CustomStack=== \n");
            CustomStack<string> stack = new();

            stack.Push("A");
            stack.Push("B");
            stack.Push("C");

            stack.Pop();
            Print(stack);

            Console.WriteLine("====CustomQueue=== \n");

            CustomQueue<int> queue = new(100);

            foreach (var item in Enumerable.Range(0, 99))
            {
                queue.Enqueue(item);
            }

            for (int i = 0; i < 75; i++)
                queue.Dequeue();
            
            Print(queue);
            Console.ReadLine();
        }

        public static void Print(IPrintable printable) => printable.Print();

    }
}