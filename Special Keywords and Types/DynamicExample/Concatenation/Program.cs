using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Concatenation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please Enter Name ");
            dynamic fname = Console.ReadLine();
            dynamic lname = Console.ReadLine();


            dynamic fullname = fname + " " + lname;
            Console.WriteLine($"Name:- {fullname}");
            Console.WriteLine($"Data Type is {fullname.GetType()}");
            Console.ReadLine();

        }
    }
}
