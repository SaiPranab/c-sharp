using System.Text;

namespace ConsoleApp4
{
    internal class StringDemo
    {
        static void Main1(string[] args)
        {
            //char[] b = { 'A', 'B', 'C', 'D', 'E' };
            //String s1 = new String(b);
            //Console.WriteLine(s1);

            //String s2 = new String(b, 2, 2);
            //Console.WriteLine(s2);

            //String s3 = new String("C#");
            //Console.WriteLine(s3);

            //String s4 = new string(" ");
            //Console.WriteLine(s4.Length);

            //String s5 = new string("");
            //Console.WriteLine(s5.Length);

            //String s1 = new string("hello");
            //String s2 = "hello";
            //String s3 = "HELLO";
            //String s4 = "hello";
            //String s5 = "HELLO";
            //String s6 = new string("hello");

            //Console.WriteLine(s1 == s2);
            //Console.WriteLine(s2 == s3);
            //Console.WriteLine(s2 == s4);
            //Console.WriteLine(s3 == s5);
            //Console.WriteLine(s1 == s6);

            //Console.WriteLine(Object.ReferenceEquals(s1, s2));
            //Console.WriteLine(Object.ReferenceEquals(s2, s3));
            //Console.WriteLine(Object.ReferenceEquals(s2, s4));
            //Console.WriteLine(Object.ReferenceEquals(s3, s5));
            //Console.WriteLine(Object.ReferenceEquals(s1, s6));


            //---------------------------------------------------------------------------
            //Console.WriteLine('A' + "java"); // Ajava
            //Console.WriteLine("java" + 'A'); // javaA
            //Console.WriteLine('A' + "java" + 'A'); // AjavaA
            //Console.WriteLine('A' + 'A' + "java" + 'A' + 'A'); // 130javaAA
            //Console.WriteLine("java" + 'A' + 10 + 10 + 'A'); // javaA1010A
            //Console.WriteLine('A' + 10 + 10 + 'A' + "java"); // //150java


            //---------------------------------------------------------------------------
            //String s1 = "This is a demo of java program";

            //Console.WriteLine("Size of the String is " + s1.Length); // 30
            ////Console.WriteLine(s1.charAt(18)); // j
            //Console.WriteLine(s1[18]); // j

            //int start = s1.IndexOf('j');
            //int end = s1.Length;
            //char[] cc = new char[end - start];
            //s1.CopyTo(start, cc, 2, end-start-2); // ArgumentOutOfRangeException
            //foreach(char c in cc) { Console.WriteLine(c); }

            //String s2 = "java";
            //String s3 = new String("java");
            //Console.WriteLine(Object.ReferenceEquals(s2, s3)); // matchs address
            //Console.WriteLine(s2 == s3); // matchs content
            //Console.WriteLine(s2.Equals(s3)); // matchs content

            //String s4 = "java";
            //String s5 = "Java";
            //Console.WriteLine(s4 == s5);
            ////Console.WriteLine(s4.equalsIgnoreCase(s5));
            //Console.WriteLine(s4.Equals(s5, StringComparison.OrdinalIgnoreCase));

            //String s6 = "ABCDE";
            ////byte bb[] = s6.getBytes();
            ////Console.WriteLine("See the ascii values of every character");
            ////for (byte b : bb)
            ////{
            ////    Console.WriteLine(b);
            ////}
            ////Console.WriteLine();

            //char[] cc1 = s6.ToCharArray();
            //Console.WriteLine("See the character available in Sting");
            //foreach (char c in cc1)
            //{
            //    Console.WriteLine(c);
            //}
            //Console.WriteLine();

            //String s7 = "I Like Java Language";
            //String []ss = s7.Split(" ");
            //Console.WriteLine("extract each word from the String");
            //foreach (String s in ss)
            //{
            //    Console.Write(s + "\t");
            //}
            //Console.WriteLine();

            //String s8 = s7.ToUpper();
            //Console.WriteLine(s7 + "\t" + s8);

            //String s9 = s7.ToLower();
            //Console.WriteLine(s7 + "\t" + s9);

            //String s10 = s9.ToString();
            //Console.WriteLine(s10);

            //String s11 = "java";
            //String s12 = s11.Replace("a", "k");
            //Console.WriteLine(s11 + "\t" + s12);

            //String con = String.Concat("Java", "Techno");
            //Console.WriteLine(s11 + "\t" + con);

            //---------------------------------------------------------------------------
            //    String s1 = "This is a demo of java program";
            //    Console.WriteLine(s1.StartsWith("This"));
            //    Console.WriteLine(s1.EndsWith("program"));

            //    int idx1 = s1.IndexOf("a"); // 8
            //    Console.WriteLine("First available : " + idx1);
            //    int idx2 = s1.IndexOf("a", idx1 + 1);
            //    Console.WriteLine("second available : " + idx2); // 19
            //    int idx3 = s1.LastIndexOf("a");
            //    Console.WriteLine("last available : " + idx3);

            //    String ss = "    java    ";
            //    String ss1 = ss.Trim();
            //    Console.WriteLine(ss.Length + "\t" + ss1.Length);

            //    String a1 = "java";
            //    String a2 = "java";
            //    String a3 = "JAVA";
            //    Console.WriteLine(a1.GetHashCode() + "\t" + a2.GetHashCode() + "\t" + a3.GetHashCode());

            //    String b1 = "hello";
            //    String b2 = "hello";
            //    String b3 = "hell";
            //    String b4 = "hii";
            //    Console.WriteLine(b1.CompareTo(b2)); // 0
            //    Console.WriteLine(b1.CompareTo(b3)); // 1
            //    Console.WriteLine(b1.CompareTo(b4)); // -4
            //    Console.WriteLine(b4.CompareTo(b1)); // 4
            //                                          // character ascii values will be compared always
            //                                          // otherwise how many characters left it will return like a1 & a3 if a1 = javab then it returns 2 rather than

            //    String data = Convert.ToString(129);
            //    data += 1;
            //    Console.WriteLine(data);

            //    String sub = s1.Substring(23, 6);
            //    Console.WriteLine(sub);


            //============================ String Builder ==========================
            StringBuilder sb = new StringBuilder("Java");
            StringBuilder sb1 = sb;
            sb.Append(" Tech");

            Console.WriteLine(sb);
            Console.WriteLine(sb1);

            String s1 = sb1.ToString();
            Console.WriteLine(String.Concat(s1.Reverse()));
            //String s2 = s1.Concat("lalal;
            //Console.WriteLine(s1);
            //Console.WriteLine(s2);
        }
    }
}
