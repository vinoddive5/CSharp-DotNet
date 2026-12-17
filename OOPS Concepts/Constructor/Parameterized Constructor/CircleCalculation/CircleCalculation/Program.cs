using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircleCalculation
{
    internal class Program
    {
        class Circle
        {
            double Radius;

            public Circle(double r)
            {
                Radius = r;
            }

            public void DisplayArea()
            {
                Console.WriteLine($"Area of Circle is {Math.PI * Radius * Radius}");
                Console.WriteLine($"Circumference of Circle is {2 * Math.PI * Radius}");
            }
        }
        static void Main(string[] args)
        {
            Circle obj = new Circle(5);
            obj.DisplayArea();

            Console.ReadLine();
        }
    }
}
