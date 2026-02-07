using System;

namespace DataStructures.Trie
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Trie trie = new();

            trie.Add("developer");
            trie.Add("development");
            trie.Add("debug");
            trie.Add("deployment");
            trie.Add("database");
            trie.Add("design");
            trie.Print();

            Console.ReadLine();

        }
    }
}