using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class _08_list_in_c_
    {
        void hello2()
        {
            // -------------------------
            // Creating the list
            // -------------------------
            List<string> list = new List<string>();

            Console.WriteLine("Initial Size: " + list.Count);
            Console.WriteLine("Initial Capacity: " + list.Capacity);

            list.Add("Java");
            list.Add("Python");
            list.Add("C");
            list.Add("C++");
            list.Add("Javascript");

            Console.WriteLine("After Adding Size: " + list.Count);
            Console.WriteLine("After Adding Capacity: " + list.Capacity);

            Console.WriteLine("Values are:");
            foreach (var item in list)
                Console.WriteLine(item);

            // -------------------------
            // Contains & Exists
            // -------------------------
            Console.WriteLine("Contains 'C++': " + list.Contains("C++")); // True
            Console.WriteLine("Exists 'java' (ignore case): " +
                list.Exists(e => e.Equals("java", StringComparison.OrdinalIgnoreCase))); // True

            // -------------------------
            // Find, FindAll, FindIndex, FindLast, FindLastIndex
            // -------------------------
            string firstWithC = list.Find(e => e.StartsWith("C")) ?? "Lululu"; // Returns first match
            Console.WriteLine("Find first starting with 'C': " + firstWithC);

            List<string> allWithC = list.FindAll(e => e.Contains("C")); // All matches
            Console.WriteLine("FindAll containing 'C': " + string.Join(", ", allWithC));

            int firstIndex = list.FindIndex(e => e.StartsWith("C")); // Index of first match
            int lastIndex = list.FindLastIndex(e => e.StartsWith("C")); // Index of last match
            Console.WriteLine("First index starting with 'C': " + firstIndex);
            Console.WriteLine("Last index starting with 'C': " + lastIndex);

            string lastWithC = list.FindLast(e => e.StartsWith("C")); // Last match
            Console.WriteLine("FindLast starting with 'C': " + lastWithC);

            // -------------------------
            // Insert and InsertRange
            // -------------------------
            list.Insert(1, "Ruby"); // Insert at index 1
            list.InsertRange(2, new List<string> { "Go", "Rust" }); // Insert multiple at index 2

            Console.WriteLine("After Insert & InsertRange:");
            list.ForEach(Console.WriteLine);

            // -------------------------
            // Remove, RemoveAt, RemoveAll
            // -------------------------
            list.Remove("C++"); // Remove by value
            list.RemoveAt(0); // Remove by index
            list.RemoveAll(e => e.StartsWith("J")); // Remove all starting with 'J'

            Console.WriteLine("After Remove operations:");
            list.ForEach(Console.WriteLine);

            // -------------------------
            // Reverse
            // -------------------------
            list.Reverse();
            Console.WriteLine("After Reverse:");
            list.ForEach(Console.WriteLine);

            // -------------------------
            // Sort
            // -------------------------
            list.Sort(); // Alphabetical
            Console.WriteLine("After Sort:");
            list.ForEach(Console.WriteLine);

            list.Sort((a, b) => b.Length.CompareTo(a.Length)); // Custom sort by length descending
            Console.WriteLine("After Custom Sort by Length Desc:");
            list.ForEach(Console.WriteLine);

            // -------------------------
            // Max, Min, MaxBy, MinBy (LINQ)
            // -------------------------
            Console.WriteLine("Max (alphabetical): " + list.Max());
            Console.WriteLine("Min (alphabetical): " + list.Min());

            Console.WriteLine("MaxBy Length: " + list.MaxBy(e => e.Length));
            Console.WriteLine("MinBy Length: " + list.MinBy(e => e.Length));

            // -------------------------
            // Clear
            // -------------------------
            list.Clear();
            Console.WriteLine("After Clear, Size: " + list.Count);
        }
    }
}
