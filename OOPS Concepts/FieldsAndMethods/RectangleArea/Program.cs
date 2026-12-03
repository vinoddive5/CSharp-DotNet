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
            public double Length;
            public double Width;

            public void CalculateArea()
            {
                double Area = Length * Width;
                Console.WriteLine($"Area of Rectangle is {Area}");
            }

        }
        static void Main(string[] args)
        {
            Rectangle obj = new Rectangle();
            obj.Length = 14;
            obj.Width = 10;
            obj.CalculateArea();
            Console.ReadLine();
        }
    }
}
