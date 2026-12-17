using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RectangleArea
{
    internal class Program
    {
        class Rectangle
        {
            double length, width;

            public Rectangle(double l, double w)
            {
                length = l;
                width = w;

            }

            public void DisplayArea()
            {
                Console.WriteLine($"Area of Rectangle is {length * width}");
            }
        }
        static void Main(string[] args)
        {
            Rectangle obj = new Rectangle(10,5);
            obj.DisplayArea();

            Console.ReadLine();
        }
    }
}
