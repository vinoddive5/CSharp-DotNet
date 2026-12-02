using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dynamic_Varibale_Addition
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please Enter a Value ");
            dynamic a = Convert.ToInt32(Console.ReadLine());
            dynamic b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Addition is {a + b}");
            Console.ReadLine();
        }
    }
}
