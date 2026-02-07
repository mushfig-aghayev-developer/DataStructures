using System;

namespace DataStructures.SortedList
{
    public class Program
    {
        /*
         Key: 2, Value: two
         Key: 3, Value: three
         Key: 4, Value: four
         */

        public static void Main(string[] args)
        {
            CustomSortedList<int, string> list = new CustomSortedList<int, string>();
            list.Add(1, "one");
            list.Add(2, "two");
            list.Add(4, "four");
            list.Add(3, "three");


            list.ContainsKey(1);
            var test = list.IndexofValue("one");
            list.Remove(1);

            foreach (var item in list)
            {
                Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
            }
        }
    }
}