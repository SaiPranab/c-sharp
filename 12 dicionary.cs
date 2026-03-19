using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class _12_dicionary
    {
        static void Main2222222()
        {
            Dictionary<int, string> students = new Dictionary<int, string>();

            students.Add(101, "Alice");
            students.Add(102, "Bob");
            students.TryAdd(103, "Charlie");

            Console.WriteLine("Dictionary Elements:");
            foreach (var item in students)
            {
                Console.WriteLine(item.Key + " -> " + item.Value);
            }

            Console.WriteLine("\nContains Key 101: " + students.ContainsKey(101));
            Console.WriteLine("Contains Value Bob: " + students.ContainsValue("Bob"));

            if (students.TryGetValue(102, out string name))
            {
                Console.WriteLine("\nStudent 102: " + name);
            }

            Console.WriteLine("\nKeys:");
            foreach (var k in students.Keys)
                Console.WriteLine(k);

            Console.WriteLine("\nValues:");
            foreach (var v in students.Values)
                Console.WriteLine(v);

            students.Remove(101);

            Console.WriteLine("\nAfter Removing 101:");
            foreach (var item in students)
            {
                Console.WriteLine(item.Key + " -> " + item.Value);
            }

            students.Clear();
            Console.WriteLine("\nCount after Clear: " + students.Count);




            // =================== Sorted Dictionary ========================
            SortedDictionary<int, string> students1 = new SortedDictionary<int, string>();

            students1.Add(103, "Charlie");
            students1.Add(101, "Alice");
            students1.Add(102, "Bob");

            Console.WriteLine("SortedDictionary Elements:");

            foreach (var item in students1)
            {
                Console.WriteLine(item.Key + " -> " + item.Value);
            }

            Console.WriteLine("\nContains Key 101: " + students1.ContainsKey(101));

            students1.Remove(102);

            Console.WriteLine("\nAfter Removing 102:");
            foreach (var item in students1)
            {
                Console.WriteLine(item.Key + " -> " + item.Value);
            }

            students1.Clear();
            Console.WriteLine("\nCount after Clear: " + students1.Count);
        }
    }
}
