using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Lab3.Classes
{
    /// <summary>
    /// Generic linked list
    /// </summary>
    public class MyLinkedList<T> : IEnumerable<T> where T : IComparable<T>, IEquatable<T>
    {
        /// <summary>
        /// Node class
        /// </summary>
        private sealed class Node
        {
            public T Data { get; private set; }
            public Node Next { get; set; }
            public Node(T data, Node address = null)
            {
                this.Data = data;
                this.Next = address;
            }
        }

        private Node Head;
        private Node Tail;
        private Node Current;
        public int Count { get; private set; }

        public MyLinkedList()
        {
            this.Head = null;
            this.Tail = null;
            this.Count = 0;
        }

        /// <summary>
        /// Adds an object to the end of the list
        /// </summary>
        public void Append(T data)
        {
            Node newNode = new Node(data);
            if (this.Head == null)
            {
                Head = newNode;
                Tail = newNode;
            }
            else
            {
                Tail.Next = newNode;
                Tail = newNode;
            }
            Count++;
        }

        /// <summary>
        /// Creates copy of the linked list
        /// </summary>
        public MyLinkedList<T> Clone()
        {
            MyLinkedList<T> newList = new MyLinkedList<T>();
            for (Node node = Head; node != null; node = node.Next)
            {
                newList.Append(node.Data);
            }
            return newList;
        }
        /// <summary>
        /// Removes taxies that have the same Model (Duplicates)
        /// </summary>
        public void RemoveDuplicates()
        {
            for (Node current = Head; current != null; current = current.Next)
            {
                Node runner = current;

                while (runner.Next != null)
                {
                    
                    if(current.Data.Equals(runner.Next.Data))
                    {
                        runner.Next = runner.Next.Next;
                        Count--;

                        if (runner.Next == null)
                        {
                            Tail = runner;
                        }
                    }
                    else
                    {
                        runner = runner.Next;
                    }
                }
            }
        }

        public void Sort()
        {
            if (Head == null || Head.Next == null)
            {
                return;
            }

            bool swapped;

            do
            {
                swapped = false;

                Node prev = null;
                Node current = Head;

                while (current != null && current.Next != null)
                {
                    Node next = current.Next;

                    if (current.Data.CompareTo(next.Data) > 0)
                    {
                        if (prev == null)
                            Head = next;
                        else
                            prev.Next = next;

                        current.Next = next.Next;
                        next.Next = current;
                        swapped = true;
                        prev = next;
                    }
                    else
                    {
                        prev = current;
                        current = current.Next;
                    }
                }

            } while (swapped);

            Node tail = Head;
            while (tail.Next != null) tail = tail.Next;
            Tail = tail;

        }
        /// <summary>
        /// Returns an enumerator that iterates through the linked list.
        /// </summary>
        public IEnumerator<T> GetEnumerator()
        {
            for (Node node = Head; node != null; node = node.Next)
            {
                yield return node.Data;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// Sets the internal pointer to the first node.
        /// </summary>
        public void Begin()
        {
            Current = Head;
        }

        /// <summary>
        /// Moves the internal pointer to the next node.
        /// </summary>
        public void Next()
        {
            if (Current != null)
                Current = Current.Next;
        }

        /// <summary>
        /// Checks if the current node exists.
        /// </summary>
        public bool Exist()
        {
            return Current != null;
        }

        /// <summary>
        /// Returns the data of the current node.
        /// </summary>
        public T Get()
        {
            if(Current.Data is ICloneable cloneable)
            {
                return (T)cloneable.Clone();
            }

            return Current.Data;
        }
    }
}