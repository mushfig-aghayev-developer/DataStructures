using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataStructures.LinkedList
{
    public class CustomLinkedList<T> : IEnumerable<T>
    {
        private int _count;

        public Node<T> Head { get; private set; }

        public Node<T> Tail { get; private set; }

        public int Count => _count;

        public void AddFirst(T data)
        {
            var node = new Node<T>(data);
            if (Head is null)
            {
                Head = Tail = node;
            }
            else
            {
                node.Tail = Head;
                Head = node;
            }
            _count++;
        }

        public void AddLast(T data)
        {
            var node = new Node<T>(data);
            if (Head is null)
            {
                Head = Tail = node;
            }
            else
            {
                Tail.Tail = node;
                Tail = node;
            }
            _count++;
        }

        public void AddLast(IEnumerable<T> collection)
        {
            ArgumentNullException.ThrowIfNull(collection);
            foreach (var item in collection)
                AddLast(item);
        }

        public void AddMiddle(T value)
        {
            if (Head is null)
            {
                AddFirst(value);
                return;
            }
            if (_count == 1)
            {
                AddLast(value);
                return;
            }

            int middleIndex = _count / 2;
            Node<T> current = Head;
            int counter = 0;

            while (current is not null)
            {
                if (counter == middleIndex - 1)
                {
                    var newNode = new Node<T>(value) { Tail = current.Tail };
                    current.Tail = newNode;
                    if (current == Tail)
                        Tail = newNode;
                    _count++;
                    return;
                }
                current = current.Tail;
                counter++;
            }
        }

        public void RemoveFirst()
        {
            if (Head is null) return;
            Head = Head.Tail;
            _count--;
            if (_count == 0)
                Tail = null;
        }

        public void RemoveLast()
        {
            if (Head is null) return;
            if (Head == Tail)
            {
                Head = Tail = null;
                _count = 0;
                return;
            }

            Node<T> prev = Head;
            while (prev.Tail != Tail)
                prev = prev.Tail;

            Tail = prev;
            Tail.Tail = null;
            _count--;
        }

        public bool RemoveWithValue(T data)
        {
            if (Head is null) return false;

            Node<T> current = Head;
            Node<T> previous = null;

            while (current is not null)
            {
                if (current.Head is null ? data is null : current.Head.Equals(data))
                {
                    if (previous is null)
                        Head = current.Tail;
                    else
                        previous.Tail = current.Tail;

                    if (current == Tail)
                        Tail = previous;
                    _count--;
                    return true;
                }
                previous = current;
                current = current.Tail;
            }
            return false;
        }

        /// <inheritdoc />
        public IEnumerator<T> GetEnumerator()
        {
            Node<T> current = Head;
            while (current is not null)
            {
                yield return current.Head;
                current = current.Tail;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
