using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    class Address
    {
        public string City;

        public Address(string city)
        {
            City = city;
        }
    }

    class Person
    {
        public string Name;
        public Address Address;

        public Person(string name, string city)
        {
            Name = name;
            Address = new Address(city);
        }

        // 1️. Override ToString()
        public override string ToString()
        {
            return $"Name: {Name}, City: {Address.City}";
        }

        // 2️. Override Equals()
        public override bool Equals(object obj)
        {
            if (obj is Person other)
            {
                return Name == other.Name &&
                       Address.City == other.Address.City;
            }
            return false;
        }

        // 3️. Override GetHashCode()
        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Address.City);
        }

        // 4️. Shallow Copy
        public Person ShallowCopy()
        {
            return (Person)this.MemberwiseClone();
        }

        // 5️. Deep Copy
        public Person DeepCopy()
        {
            Person copy = (Person)this.MemberwiseClone();
            copy.Address = new Address(this.Address.City);
            return copy;
        }

        // 6️. Finalize (Destructor)
        ~Person()
        {
            Console.WriteLine("Destructor called for " + Name);
        }
    }

    class ObjectDemo
    {
        static void Main2()
        {
            Person p1 = new Person("John", "New York");

            // ToString()
            Console.WriteLine("ToString(): " + p1.ToString());

            // GetType()
            Console.WriteLine("GetType(): " + p1.GetType());

            // GetHashCode()
            Console.WriteLine("GetHashCode(): " + p1.GetHashCode());

            // Equals (instance)
            Person p2 = new Person("John", "New York");
            Console.WriteLine("Equals(): " + p1.Equals(p2));

            // Static Equals
            Console.WriteLine("Static Equals(): " + object.Equals(p1, p2));

            // ReferenceEquals
            Console.WriteLine("ReferenceEquals(): " + object.ReferenceEquals(p1, p2));

            // -------------------------
            // SHALLOW COPY
            // -------------------------
            Person shallow = p1.ShallowCopy();
            shallow.Address.City = "Los Angeles";

            Console.WriteLine("\nAfter Shallow Copy Change:");
            Console.WriteLine("Original: " + p1);
            Console.WriteLine("Shallow : " + shallow);

            // -------------------------
            // DEEP COPY
            // -------------------------
            Person p3 = new Person("Alice", "Chicago");
            Person deep = p3.DeepCopy();
            deep.Address.City = "Houston";

            Console.WriteLine("\nAfter Deep Copy Change:");
            Console.WriteLine("Original: " + p3);
            Console.WriteLine("Deep    : " + deep);

            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
    }
}