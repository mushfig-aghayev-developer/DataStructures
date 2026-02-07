using System;

namespace DataStructures.DoublyLinkedList
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var list = new DoublyLinkedList<int>();

            // Add 6 at end:     [6]
            list.AddLast(6);
            // Add 5 at end:     [6, 5]
            list.AddLast(5);
            // Add 0 at start:   [0, 6, 5]
            list.AddFirst(0);
            // Add 3 and 4:      [0, 6, 5, 3, 4]
            list.AddLast(new[] { 3, 4 });
            // Insert 100 in middle (after index 1): [0, 6, 100, 5, 3, 4]
            list.AddMiddle(100);
            // Remove last (4):  [0, 6, 100, 5, 3]
            list.RemoveLast();
            // Insert 105 in middle: [0, 6, 105, 100, 5, 3]
            list.AddMiddle(105);


            // Serialize the list to JSON format and display it
            var json = System.Text.Json.JsonSerializer.Serialize(list);
            Console.WriteLine("Json output \n" + json); // Expected output: [0,6,105,100,5,3]



            Console.WriteLine($"Count: {list.Count}");
            Print(list);
            // 0, 6, 105, 100, 5, 3

            Console.WriteLine("\n Reverse (using Tail/Previous):");
            PrintReverse(list);

            Console.ReadLine();
        }

        static void Print<T>(DoublyLinkedList<T> list)
        {
            foreach (var item in list)
                Console.WriteLine(item);
        }

        static void PrintReverse<T>(DoublyLinkedList<T> list)
        {
            var current = list.Tail;
            while (current is not null)
            {
                Console.WriteLine(current.Value);
                current = current.Previous;
            }
        }
    }
}