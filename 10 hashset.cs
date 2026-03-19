using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class _10_sorted_set
    {
        public static void Main10(string[] args)
        {
            Console.WriteLine("====== HashSet Example ======\n");

            HashSet<string> languages = new HashSet<string>();

            // Add
            languages.Add("Java");
            languages.Add("Python");
            languages.Add("C");
            languages.Add("C++");
            languages.Add("Java"); // duplicate ignored

            Console.WriteLine("Initial HashSet:");
            Print(languages);

            // Count
            Console.WriteLine("\nCount: " + languages.Count);

            // Contains
            Console.WriteLine("Contains Python? " + languages.Contains("Python"));

            // Remove
            languages.Remove("C");

            Console.WriteLine("\nAfter Remove(C):");
            Print(languages);

            // RemoveWhere
            languages.RemoveWhere(x => x.StartsWith("C"));

            Console.WriteLine("\nAfter RemoveWhere(Start with C):");
            Print(languages);

            // Add more values
            languages.Add("Rust");
            languages.Add("Go");
            languages.Add("Javascript");

            Console.WriteLine("\nAfter Adding More:");
            Print(languages);

            // TryGetValue
            if (languages.TryGetValue("Rust", out string found))
            {
                Console.WriteLine("\nTryGetValue Found: " + found);
            }

            // CopyTo
            string[] arr = new string[languages.Count];
            languages.CopyTo(arr);

            Console.WriteLine("\nCopied to Array:");
            foreach (var item in arr)
                Console.WriteLine(item);

            // EnsureCapacity
            languages.EnsureCapacity(20);

            // TrimExcess
            languages.TrimExcess();

            // ======================
            // SET OPERATIONS
            // ======================

            HashSet<string> setA = new HashSet<string>()
        {
            "Java","Python","C#","Go"
        };

            HashSet<string> setB = new HashSet<string>()
        {
            "Python","Go","Rust","Kotlin"
        };

            Console.WriteLine("\nSet A:");
            Print(setA);

            Console.WriteLine("\nSet B:");
            Print(setB);

            // Union
            HashSet<string> union = new HashSet<string>(setA);
            union.UnionWith(setB);

            Console.WriteLine("\nUnion:");
            Print(union);

            // Intersection
            HashSet<string> intersection = new HashSet<string>(setA);
            intersection.IntersectWith(setB);

            Console.WriteLine("\nIntersection:");
            Print(intersection);

            // Except
            HashSet<string> except = new HashSet<string>(setA);
            except.ExceptWith(setB);

            Console.WriteLine("\nExcept (A - B):");
            Print(except);

            // Symmetric Except
            HashSet<string> symmetric = new HashSet<string>(setA);
            symmetric.SymmetricExceptWith(setB);

            Console.WriteLine("\nSymmetric Except:");
            Print(symmetric);

            // Subset
            Console.WriteLine("\nIs subset: " + intersection.IsSubsetOf(setA));

            // Superset
            Console.WriteLine("Is superset: " + setA.IsSupersetOf(intersection));

            // Overlaps
            Console.WriteLine("Overlaps: " + setA.Overlaps(setB));

            // SetEquals
            Console.WriteLine("SetEquals: " + setA.SetEquals(setB));

            // Clear
            languages.Clear();

            Console.WriteLine("\nAfter Clear Count: " + languages.Count);

        }

        static void Print(HashSet<string> set)
        {
            foreach (var item in set)
                Console.WriteLine(item);
        }
    }
}
