using System;
using System.Collections.Generic;
using System.Text;

namespace LinkedListImplementation
{
    internal class Node
    {
        private int data;
        public int Data { get; set; }
        private Node next;
        public Node Next { get; set; }
        public Node(int data)
        {
            Data = data;
            Next = null;
        }
    }
}
