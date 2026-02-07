using System;
using System.Collections;

namespace DataStructures.DoublyLinkedList
{
    public class DoublyLinkedList<T> : IEnumerable<T>
    {
        private int _count;

        public DoublyNode<T>? Head { get; private set; }

        public DoublyNode<T>? Tail { get; private set; }

        public int Count => _count;

        public void AddFirst(T data)
        {
            var node = new DoublyNode<T>(data);
            if (Head is null)
            {
                Head = Tail = node;
            }
            else
            {
                node.Next = Head;
                Head.Previous = node;
                Head = node;
            }
            _count++;
        }

        public void AddLast(T data)
        {
            var node = new DoublyNode<T>(data);
            if (Head is null)
            {
                Head = Tail = node;
            }
            else
            {
                Tail!.Next = node;
                node.Previous = Tail;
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
            DoublyNode<T>? current = Head;
            int counter = 0;

            while (current is not null)
            {
                if (counter == middleIndex - 1)
                {
                    var newNode = new DoublyNode<T>(value)
                    {
                        Next = current.Next,
                        Previous = current
                    };
                    current.Next = newNode;
                    if (newNode.Next is not null)
                        newNode.Next.Previous = newNode;
                    if (current == Tail)
                        Tail = newNode;
                    _count++;
                    return;
                }
                current = current.Next;
                counter++;
            }
        }

        public void RemoveFirst()
        {
            if (Head is null) return;
            Head = Head.Next;
            if (Head is null)
                Tail = null;
            else
                Head.Previous = null;
            _count--;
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

            Tail = Tail!.Previous;
            Tail!.Next = null;
            _count--;
        }

        public bool RemoveWithValue(T data)
        {
            if (Head is null) return false;

            DoublyNode<T>? current = Head;

            while (current is not null)
            {
                if (current.Value is null ? data is null : current.Value.Equals(data))
                {
                    if (current.Previous is null)
                        Head = current.Next;
                    else
                        current.Previous.Next = current.Next;

                    if (current.Next is null)
                        Tail = current.Previous;
                    else
                        current.Next.Previous = current.Previous;

                    _count--;
                    return true;
                }
                current = current.Next;
            }
            return false;
        }

        /// <inheritdoc />
        public IEnumerator<T> GetEnumerator()
        {
            DoublyNode<T>? current = Head;
            while (current is not null)
            {
                yield return current.Value;
                current = current.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
