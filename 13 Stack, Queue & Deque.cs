using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class _13_Stack___Queue
    {
        static void Mainaa()
        {
            Stack<int> stack = new Stack<int>();

            stack.Push(10);
            stack.Push(20);
            stack.Push(30);

            Console.WriteLine("Stack Elements:");
            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("\nPeek: " + stack.Peek());

            Console.WriteLine("Pop: " + stack.Pop());

            Console.WriteLine("\nAfter Pop:");
            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("\nContains 10: " + stack.Contains(10));

            stack.Clear();
            Console.WriteLine("Count after Clear: " + stack.Count);



            // ====================== Queue ===========================
            Queue<string> queue = new Queue<string>();

            queue.Enqueue("Task1");
            queue.Enqueue("Task2");
            queue.Enqueue("Task3");

            Console.WriteLine("Queue Elements:");
            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("\nPeek: " + queue.Peek());

            Console.WriteLine("Dequeue: " + queue.Dequeue());

            Console.WriteLine("\nAfter Dequeue:");
            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("\nContains Task2: " + queue.Contains("Task2"));

            queue.Clear();
            Console.WriteLine("Count after Clear: " + queue.Count);



            // ======================== Dequeue ==============================
            Deque<int> deque = new Deque<int>();

            deque.AddFront(10);
            deque.AddRear(20);
            deque.AddFront(5);
            deque.AddRear(30);

            Console.WriteLine("Deque Elements:");
            deque.Display();

            Console.WriteLine("Front Element: " + deque.PeekFront());
            Console.WriteLine("Rear Element: " + deque.PeekRear());

            Console.WriteLine("Removed Front: " + deque.RemoveFront());
            Console.WriteLine("Removed Rear: " + deque.RemoveRear());

            Console.WriteLine("After Removals:");
            deque.Display();

            Console.WriteLine("Count: " + deque.Count());
        }
    }

    class Deque<T>
    {
        private LinkedList<T> list = new LinkedList<T>();

        // Insert at front
        public void AddFront(T value)
        {
            list.AddFirst(value);
        }

        // Insert at rear
        public void AddRear(T value)
        {
            list.AddLast(value);
        }

        // Remove from front
        public T RemoveFront()
        {
            if (list.Count == 0)
                throw new InvalidOperationException("Deque is empty");

            T value = list.First.Value;
            list.RemoveFirst();
            return value;
        }

        // Remove from rear
        public T RemoveRear()
        {
            if (list.Count == 0)
                throw new InvalidOperationException("Deque is empty");

            T value = list.Last.Value;
            list.RemoveLast();
            return value;
        }

        // Peek front
        public T PeekFront()
        {
            return list.First.Value;
        }

        // Peek rear
        public T PeekRear()
        {
            return list.Last.Value;
        }

        public int Count()
        {
            return list.Count;
        }

        public void Display()
        {
            foreach (var item in list)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }
    }
}
