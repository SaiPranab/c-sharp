using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ConsoleApp4
{
    [Serializable]
    public class Emp
    {
        public string Name { get; set; }

        //[NonSerialized] // This field will NOT be serialized
        //public int Age;

        [JsonIgnore] // Skip during JSON Serialization
        public int Age;
    }

    internal class _05_Seialization
    {
        static void Main5(string[] args)
        {
            Emp person = new Emp { Name = "Alice", Age = 30 };

            //using (FileStream fs = new FileStream("person.bin", FileMode.Create))
            //{
            //    BinaryFormatter formatter = new BinaryFormatter();
            //    formatter.Serialize(fs, person);
            //}

            //// Deserialize
            //using (FileStream fs = new FileStream("person.bin", FileMode.Open))
            //{
            //    BinaryFormatter formatter = new BinaryFormatter();
            //    Emp deserialized = (Emp)formatter.Deserialize(fs);

            //    Console.WriteLine($"Name: {deserialized.Name}"); // Alice
            //    Console.WriteLine($"Age: {deserialized.Age}");   // 0 (default int)
            //}



            //  ========================== JSON Serialization & Deserialization ======================
            // Serialize object to JSON and save to file
            string jsonString = JsonSerializer.Serialize(person);
            File.WriteAllText("person.json", jsonString);
            Console.WriteLine("Object serialized to person.json");

            // Deserialize JSON from file back to object
            string jsonFromFile = File.ReadAllText("person.json");
            Emp deserializedPerson = JsonSerializer.Deserialize<Emp>(jsonFromFile);
            Console.WriteLine($"Deserialized Name: {deserializedPerson.Name}, Age: {deserializedPerson.Age}");
        }
    }
}
