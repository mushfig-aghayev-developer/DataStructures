using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataStructures.LinkedList
{
    public class Node<T>
    {
        public T Head { get; set; }
        public Node<T> Tail { get; set; }

        public Node(T data)
        {
            Head = data;
        }
    }
}
