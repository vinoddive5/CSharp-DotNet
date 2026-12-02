using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rectangle_Area
{
    internal class Program
    {
        class Rectangle
        {
            public double Length, Width;

        }
        static void Main(string[] args)
        {
            Rectangle obj = new Rectangle();
            obj.Length = 5.5;
            obj.Width = 10;

            double Area = obj.Length * obj.Width;

            Console.WriteLine($"Area of Rectangle is {Area}"); 
            Console.ReadLine();

        }
    }
}
