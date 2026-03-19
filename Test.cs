using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    
    public sealed class Demo: ICloneable
    {
        static Demo dd;

        Demo()
        {
            Console.WriteLine("Object constructed");
        }

        int data {  get; set; }

        public static Demo createInstance()
        {
            if(dd == null)
            {
                dd = new Demo();
            }

            return dd;
        }

        // Prevent cloning
        public object Clone()
        {
            throw new NotSupportedException("Cloning is not allowed.");
        }
    }
}
