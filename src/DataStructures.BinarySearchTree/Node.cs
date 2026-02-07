using System;

namespace DataStructures.BinarySearchTree
{
    public class Node
    {
        public Node(int val)
        {
            Val = val;
        }

        public int Val { get; set; }
        public Node LeftNode { get; set; }
        public Node RightNode { get; set; }
    }
}
