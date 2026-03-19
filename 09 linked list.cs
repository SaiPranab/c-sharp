using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class _09_linked_list
    {
        void LinkedListExample()
        {
            // ==============================
            // LinkedList<T> Example
            // ==============================
            Console.WriteLine("\n========== LinkedList<T> Example ==========");
            LinkedList<string> linkedList = new LinkedList<string>();

            // AddFirst / AddLast
            linkedList.AddLast("Java");
            linkedList.AddLast("Python");
            linkedList.AddLast("C++");
            linkedList.AddFirst("Go");

            // InsertBefore / InsertAfter
            var node = linkedList.Find("Python");
            linkedList.AddBefore(node, "Ruby");
            linkedList.AddAfter(node, "Rust");

            // Update via node
            var nodeToUpdate = linkedList.Find("Python");
            if (nodeToUpdate != null) nodeToUpdate.Value = "C#";

            // Remove / RemoveFirst / RemoveLast / RemoveAll equivalent
            linkedList.Remove("C++");
            linkedList.RemoveFirst();
            linkedList.RemoveLast();

            // Traverse forward
            Console.WriteLine("\nForward traversal:");
            foreach (var item in linkedList)
                Console.WriteLine(item);

            // Traverse backward
            Console.WriteLine("\nBackward traversal:");
            var current = linkedList.Last;
            while (current != null)
            {
                Console.WriteLine(current.Value);
                current = current.Previous;
            }

            Console.WriteLine("\nContains 'C#'? " + linkedList.Contains("C#"));
            linkedList.Clear();
            Console.WriteLine("After Clear, LinkedList Count: " + linkedList.Count);

        }
    }
}
