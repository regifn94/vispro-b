using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vispro_console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string name = "Faithly";
            //int sum = 5 + 5;
            //Console.WriteLine("Hello " + name);
            //Console.WriteLine("hasil penjumlahan = " + sum);

            int number = Convert.ToInt32(Console.ReadLine());
            //if (number % 2 == 0)
            //{
            //    Console.WriteLine("Bilangan Genap");
            //}
            //else
            //{
            //    Console.WriteLine("Bilangan Ganjil");
            //}

            //for (int i =0; i< number; i++)
            //{
            //    for(int j = 0; j< i; j++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}
            int i = 0;
            Console.WriteLine("number = " + number);
            Console.WriteLine("i = "+ i);
            while (i<number)
            {
                Console.WriteLine("*");
                i++;
            }
        }
    }
}
