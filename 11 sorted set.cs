using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class _11_sorted_set
    {
        public static void Main11(string[] args)
        {
            Console.WriteLine("====== SortedSet Example ======\n");

            SortedSet<int> numbers = new SortedSet<int>();

            // Add
            numbers.Add(10);
            numbers.Add(5);
            numbers.Add(20);
            numbers.Add(15);
            numbers.Add(5); // duplicate ignored

            Console.WriteLine("SortedSet Elements:");
            Print(numbers);

            // Count
            Console.WriteLine("\nCount: " + numbers.Count);

            // Contains
            Console.WriteLine("Contains 15? " + numbers.Contains(15));

            // Min & Max
            Console.WriteLine("Min: " + numbers.Min);
            Console.WriteLine("Max: " + numbers.Max);

            // Remove
            numbers.Remove(10);

            Console.WriteLine("\nAfter Removing 10:");
            Print(numbers);

            // RemoveWhere
            numbers.RemoveWhere(n => n > 15);

            Console.WriteLine("\nAfter RemoveWhere > 15:");
            Print(numbers);

            // Reverse order
            Console.WriteLine("\nReverse Traversal:");
            foreach (var n in numbers.Reverse())
                Console.WriteLine(n);

            // Range View
            numbers.Add(30);
            numbers.Add(40);
            numbers.Add(50);

            Console.WriteLine("\nFull Set:");
            Print(numbers);

            var range = numbers.GetViewBetween(15, 40);

            Console.WriteLine("\nRange (15 - 40):");
            Print(range);

            // TryGetValue
            if (numbers.TryGetValue(30, out int value))
            {
                Console.WriteLine("\nTryGetValue Found: " + value);
            }

            // ======================
            // Set Operations
            // ======================

            SortedSet<int> setA = new SortedSet<int> { 1, 2, 3, 4, 5 };
            SortedSet<int> setB = new SortedSet<int> { 4, 5, 6, 7 };

            Console.WriteLine("\nSet A:");
            Print(setA);

            Console.WriteLine("\nSet B:");
            Print(setB);

            // Union
            SortedSet<int> union = new SortedSet<int>(setA);
            union.UnionWith(setB);

            Console.WriteLine("\nUnion:");
            Print(union);

            // Intersection
            SortedSet<int> intersection = new SortedSet<int>(setA);
            intersection.IntersectWith(setB);

            Console.WriteLine("\nIntersection:");
            Print(intersection);

            // Except
            SortedSet<int> except = new SortedSet<int>(setA);
            except.ExceptWith(setB);

            Console.WriteLine("\nExcept (A - B):");
            Print(except);

            // Symmetric Except
            SortedSet<int> symmetric = new SortedSet<int>(setA);
            symmetric.SymmetricExceptWith(setB);

            Console.WriteLine("\nSymmetric Except:");
            Print(symmetric);

            // Relationship checks
            Console.WriteLine("\nIsSubsetOf: " + intersection.IsSubsetOf(setA));
            Console.WriteLine("IsSupersetOf: " + setA.IsSupersetOf(intersection));
            Console.WriteLine("Overlaps: " + setA.Overlaps(setB));
            Console.WriteLine("SetEquals: " + setA.SetEquals(setB));

            // Clear
            numbers.Clear();
            Console.WriteLine("\nAfter Clear Count: " + numbers.Count);
        }

        static void Print(IEnumerable<int> set)
        {
            foreach (var item in set)
                Console.WriteLine(item);
        }
    }
}
