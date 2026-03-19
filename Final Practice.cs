using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
	//private class Employee {
	//	public int id { get; set; }
	//	public string name { get; set; }
	//	public double salary { get; set; }
	//}

    	internal class Final_Practice
    	{
		public static void Main1() {
			Console.WriteLine("Enter bool type value");
			bool isRequired = Convert.ToBoolean(Console.ReadLine());
			Console.WriteLine("boolean value : " + isRequired);

            Console.WriteLine("Enter byte type value");
            byte b = Convert.ToByte(Console.ReadLine());
            Console.WriteLine("byte value : " + b);

            Console.WriteLine("Enter short type value");
            short s = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("short value : " + s);
            
            Console.WriteLine("Enter char type value");
            char c = Convert.ToChar(Console.ReadLine());
            Console.WriteLine("char value : " + c);

            Console.WriteLine("Enter int type value");
            int i = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("int value : " + i);

            Console.WriteLine("Enter float type value");
            float f = Convert.ToSingle(Console.ReadLine());
            Console.WriteLine("float value : " + f);

            Console.WriteLine("Enter long type value");
            long l = Convert.ToInt64(Console.ReadLine());
            Console.WriteLine("long value : " + l);

            Console.WriteLine("Enter double type value");
            double d = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Double value : " + d);

            Console.WriteLine("Enter decimal type value");
            decimal d1 = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("decimal value : " + d1);
        }
    	}
}
