using System.Runtime.InteropServices.Marshalling;
using System;

namespace ConsoleApp1
{
    internal class Program
    {
        
  
            static void Main(string[] args)
            {

            //      1.  		
            // 		Console.WriteLine("Enter a character : ");
            // 		char c = Console.ReadKey().KeyChar;

            // 		if(char.IsUpper(c)){
            // 			Console.WriteLine(char.ToLower(c));
            // 		}
            // 		if(char.IsLower(c)){
            // 			Console.WriteLine(char.ToUpper(c));
            // 		}
            // 		else{
            // 			Console.WriteLine("Enter Alphabet Only");
            // 		}

            //      2.
            //    Console.WriteLine("Enter a string to convert : ");
            //    String ss = Console.ReadLine();

            //    String newLine = "";
            //    for (int i = 0; i < ss.Length; i++)
            //    {
            //        if (char.IsUpper(ss[i]))
            //        {
            //            newLine += char.ToLower(ss[i]);
            //        }
            //        else if (char.IsLower(ss[i]))
            //        {
            //            newLine += char.ToUpper(ss[i]);
            //        }
            //        else
            //        {
            //            newLine += ss[i];
            //        }
            //    }
            //    Console.WriteLine(newLine);

            //3.

            //Console.WriteLine("Enter a string 1 : ");
            //String s1 = Console.ReadLine();

            //Console.WriteLine("Enter a string 2 : ");
            //String s2 = Console.ReadLine();


            //if (s1.Contains(s2))
            //{
            //    Console.WriteLine("String 1 contains String 2");
            //}
            //else
            //{
            //    Console.WriteLine("String 1 does not contain String 2");
            //}

            //4.

            int[] arr=new int[5];

            arr[0] = 1;
            arr[1] = 5;
            arr[2] = 2;
            arr[3] = 3;
            arr[4] = 4;

            int max1 = int.MinValue;
            int max2 = int.MinValue;

            foreach (int i in arr)
            {
                if (i > max1)
                {
                    max2 = max1;
                    max1 = i;
                }
                else if (i > max2 && i != max1)
                {
                    max2 = i;
                }
            }

                Console.WriteLine("maximum number is: " + max1);
                Console.WriteLine("second maximum  number is: " + max2);

            //5.

            











            }
        }
    }

