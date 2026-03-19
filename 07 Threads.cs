using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class _07_Threads
    {
        void hello()
        {
            Console.WriteLine("Main thread starting execution" + Thread.CurrentThread.Name);

            Thread t = new Thread(() =>
            {
                Console.WriteLine("Sleeping" + Thread.CurrentThread.Name);
                Thread.Sleep(2000);
            });

            Console.WriteLine(t.ThreadState + " -> " + Thread.CurrentThread.Name); // Unstarted

            t.Start();
            Console.WriteLine(t.ThreadState + " -> " + Thread.CurrentThread.Name); // Running or WaitSleepJoin

            //t.Join();
            Console.WriteLine(t.ThreadState + " -> " + Thread.CurrentThread.Name); // Stopped

            Console.WriteLine("Main thread ends execution" + Thread.CurrentThread.Name);
        }
    }
}
