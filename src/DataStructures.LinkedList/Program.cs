using System;

namespace DataStructures.LinkedList
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Create a new linked list to store integers
            CustomLinkedList<int> list = new();

            // Add elements to the end of the list
            list.AddLast(5);
            list.AddLast(100);
            
            // Add element to the beginning of the list
            list.AddFirst(9);
            
            // Add multiple elements to the end of the list
            list.AddLast(new[] { 1,3 });
            
            // Add element to the middle of the list
            list.AddMiddle(2);
            
            // Remove the last element from the list
            list.RemoveLast();
            
            // Add element to the middle of the list
            list.AddMiddle(50);
            
            // Serialize the list to JSON format and display it
            var json = System.Text.Json.JsonSerializer.Serialize(list);
            Console.WriteLine("Json output \n" + json); // Expected output: [9,5,50,2,100,1]

            // Get the total count of elements in the list
            var _count = list.Count; // Expected: 6 elements
            
            // Print all elements in the list
            Print(list);

            /*
           Expected output when printing:
           9
           5
           50
           2
           100
           1
            */

            Console.ReadLine();
        }

        public static void Print<T>(CustomLinkedList<T> list)
        {
            // Iterate through each element in the list and print it
            foreach (var item in list)
            {
                Console.WriteLine(item);
            }
        }

    }
}