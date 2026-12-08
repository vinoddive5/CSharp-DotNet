using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircleArea
{
    internal class Program
    {
        class Circle
        {
            public double radius;

            public Circle()
            {
                Console.WriteLine("Enter Radius ");
                radius = double.Parse(Console.ReadLine());
            }

            public void Display()
            {
                double Area = Math.PI * radius * radius;

                Console.WriteLine("Radius: " + radius);
                Console.WriteLine("Area of Cricle: " + Area.ToString("F2"));
            }
        }
        static void Main(string[] args)
        {
            Circle obj = new Circle();
            obj.Display();

            Console.ReadLine();
        }
    }
}
