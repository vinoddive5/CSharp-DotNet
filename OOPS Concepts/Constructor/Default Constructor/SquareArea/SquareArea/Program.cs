using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace SquareArea
{
    internal class Program
    {
        class Square
        {
            public double side;

            public Square()
            {
                Console.WriteLine("Enter Side: ");
                side = double.Parse(Console.ReadLine());
            }

            public void Display()
            {
                double Area = side * side;

                Console.WriteLine("Side: " + side);
                Console.WriteLine("Area of Square: " + Area.ToString("F2"));
            }
        }
        static void Main(string[] args)
        {
            Square obj = new Square();
            obj.Display();

            Console.ReadLine();
        }
    }
}
