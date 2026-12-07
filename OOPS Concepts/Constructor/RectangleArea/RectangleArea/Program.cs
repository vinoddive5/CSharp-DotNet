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
            double Length;
            double Width;

            public Rectangle(double length, double width)
            {
                Length = length;
                Width = width;
            }

            public void Display()
            {
                double Area = Length * Width;

                Console.WriteLine("Length: " + Length);
                Console.WriteLine("Width: " + Width);
                Console.WriteLine("Area: " + Area);
            }

            static void Main(string[] args)
            {
                Rectangle obj = new Rectangle(10, 5);

                obj.Display();

                Console.ReadLine();
            }
        }
    }
}
