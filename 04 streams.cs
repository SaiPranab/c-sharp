using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class _04_streams
    {
        static void Main4(string[] args)
        {
            try
            {
                // =============================== Read Data from file =================================
                //using (FileStream fs = new FileStream("D:/xyz/xyz.txt", FileMode.Open, FileAccess.Read))
                //{
                //    byte[] buffer = new byte[1024];
                //    int bytesRead;

                //    while ((bytesRead = fs.Read(buffer, 0, buffer.Length)) > 0)
                //    {
                //        string text = System.Text.Encoding.UTF8.GetString(buffer, 0, bytesRead);
                //        Console.Write(text);
                //    }
                //}



                //================================== Write Data in a file =================================
                //Console.Write("Enter some text: ");
                //string input = Console.ReadLine();

                //string path = "D:/xyz/abc.txt";

                //using (FileStream fs = new FileStream(path, FileMode.Append, FileAccess.Write))
                //using (StreamWriter writer = new StreamWriter(fs))
                //{
                //    writer.WriteLine(input);
                //}

                //Console.WriteLine("Text written successfully using FileStream!");



                //================================== Copy Data from a file =================================
                //string sourcePath = @"C:\temp\largefile.dat";
                //string destinationPath = @"C:\temp\copy.dat";

                //using (FileStream sourceStream = new FileStream(sourcePath, FileMode.Open))
                //using (FileStream destinationStream = new FileStream(destinationPath, FileMode.Create))
                //{
                //    sourceStream.CopyTo(destinationStream);
                //    sourceStream.CopyToAsync(destinationStream);
                //}



                //================================== Memory Stream =================================
                //using (MemoryStream ms = new MemoryStream())
                //{
                //    byte[] data = Encoding.UTF8.GetBytes("Hello MemoryStream!");

                //    ms.Write(data, 0, data.Length);

                //    ms.Position = 0; // Reset position to beginning

                //    byte[] buffer = new byte[ms.Length];
                //    ms.Read(buffer, 0, buffer.Length);

                //    string result = Encoding.UTF8.GetString(buffer);
                //    Console.WriteLine(result);
                //}



                //============================== Stream Reader/Writer ================================
                using (StreamReader reader = new StreamReader("sample.txt"))
                {
                    string content = reader.ReadToEnd();
                    Console.WriteLine(content);
                }


                using (StreamWriter writer = new StreamWriter("output.txt"))
                {
                    writer.WriteLine("Hello World!");
                    writer.WriteLine("This is StreamWriter example.");
                }
            }
            catch (FileNotFoundException e)
            {
                Console.WriteLine("File Not Found");
            }
        }
    }
}
