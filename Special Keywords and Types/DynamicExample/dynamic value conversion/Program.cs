using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dynamic_value_conversion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            dynamic a = 12;
            Console.WriteLine($"Value {a} --> Data Type {a.GetType()}");

            a = "Pune";
            Console.WriteLine($"Value {a} --> Data Type {a.GetType()}");

            Console.ReadLine();
        }
    }
}
