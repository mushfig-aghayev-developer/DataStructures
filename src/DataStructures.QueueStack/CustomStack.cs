using System;

namespace DataStructures.QueueStack
{
    public class CustomStack<T> : IPrintable
    {
        private const int DEFAULT_SIZE = 50;
        private T[] elements;
        private int top = -1;

        public CustomStack(int initalSize = DEFAULT_SIZE)
        {
            elements = new T[initalSize];
        }

        public void Push(T item)
        {
            if (top == elements.Length - 1)
            {
                Extend();
            }

            top++;
            elements[top] = item;
        }

        public T Pop()
        {
            if (top < 0)
                throw new InvalidOperationException("Stack is empty");
            T item = elements[top];
            elements[top--] = default;

            if (top > 0 && top == elements.Length / 4)
            {
                Shink();
            }

            return item;
        }

        private void Extend()
        {
            /*
                OLD -> 1, 2          // top = 1
                NEW -> 1, 2, 0, 0    // top = 1, capacity doubled
            */
            var newArray = new T[elements.Length * 2];
            Array.Copy(elements, newArray, elements.Length);
            elements = newArray;
        }

        private void Shink()
        {
            /*
                OLD -> 1, 2, 0, 0    // top = 1, capacity = 4
                NEW -> 1, 2          // top = 1, capacity = 2
            */
            var newArray = new T[elements.Length / 2];
            Array.Copy(elements, 0, newArray, 0, top + 1);
            elements = newArray;
        }

        public void Print()
        {
            if (top < 0)
            {
                Console.WriteLine("Stack is empty");
                return;
            }

            Console.Write("[");
            for (int i = 0; i <= top; i++)
            {
                Console.Write(elements[i]);
                if (i < top)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine("]");
        }
    }

}
