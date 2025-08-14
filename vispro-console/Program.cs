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

            int number = 2;
            if(number % 2 == 0)
            {
                Console.WriteLine("Bilangan Genap");
            }
            else
            {
                Console.WriteLine("Bilangan Ganjil");
            }
        }
    }
}
