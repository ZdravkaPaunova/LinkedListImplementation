using System;
using System.Collections.Generic;
using System.Text;

namespace LinkedListImplementation
{
    internal class LinkedList
    {
        private Node Head;
        public LinkedList()
        {
            Head = null;
        }
            public void AddLast(int value)
        {
            Node newNode = new Node(value);
            if (Head == null)
            {
                Head = newNode;
            }
            else
            {
                Node current = Head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
        }
        public void Print()
        {
            if (Head == null)
            {
                Console.WriteLine("The list is empty.");
                return;
            }
            Node current = Head;
            while (current != null)
            {
                Console.WriteLine(current.Data);
                current = current.Next;
            }
            Console.WriteLine();
        }
        public bool Contains(int value)
        {
            Node current = Head;
            while (current != null)
            {
                if (current.Data == value)
                {
                    return true;
                }
                else
                {
                    current = current.Next;
                }

            }
            return false;
        }
        public void Remove(int value)
        {
            if (Head == null)
            {
                return;
            }
            if (Head.Data == value)
            {
                Head = Head.Next;
                return;
            }
            Node current = Head;
            while (current.Next != null && current.Next.Data != value)
            {
                current = current.Next;
            }
            if (current.Next != null)
            {
                current.Next = current.Next.Next;
            }
        }

    }
}
