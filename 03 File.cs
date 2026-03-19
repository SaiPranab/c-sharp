using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class _03_File
    {
        static void Main3(string[] args)
        {
            //FileInfo file = new FileInfo("D:/ex/aa.txt");

            //Console.WriteLine("Name is : " + file.Name);
            //Console.WriteLine("FullName is : " + file.FullName);
            //Console.WriteLine("Parent Directory is : " + file.DirectoryName);
            //Console.WriteLine("Read Permission : " + file.IsReadOnly);
            //Console.WriteLine("Write Permission : " + !file.IsReadOnly);
            //Console.WriteLine("Size is : " + file.Length);
            //Console.WriteLine("Is file exists : " + file.Exists);


            //===============================================================================
            FileInfo file = new FileInfo("D:/ex/aa.txt");
            if (file.Exists)
            {
                Console.WriteLine("File already exists");
            }
            else
            {
                file.Create().Close();
                Console.WriteLine("File created");
            }

            //if(file.Exists)
            //{
            //    file.Delete();
            //    Console.WriteLine("File deleted");
            //} else
            //{
            //    Console.WriteLine("Unable to delete the file");
            //}

            if (file.Exists)
            {
                file.MoveTo("D:/ex/xyz.txt");
                Console.WriteLine("File renamed" + file);
            }
            else
            {
                Console.WriteLine("Unable to rename the file");
            }
        }
    }
}
