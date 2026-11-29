using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamicInteger
{
    internal class Program
    {
        static void Main(string[] args)
        {
            dynamic a = 100;
            Console.WriteLine($"Value of Variable is --> {a}\nand\nType of Variable is {a.GetType()}");

            Console.ReadLine();
        }
    }
}
