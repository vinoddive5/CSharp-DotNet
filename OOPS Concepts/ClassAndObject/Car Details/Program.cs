using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_Details
{
    internal class Program
    {
        class Car
        {
            public string Brand;
            public string Model;
            public double Price;

        }
        static void Main(string[] args)
        {
            Car obj = new Car();
            obj.Brand = "Toyota";
            obj.Model = "Fortuner";
            obj.Price = 3500000;

            Console.WriteLine($"---- Car Details ---- \nCar Brand - {obj.Brand} \nCar Model - {obj.Model} \nCar Price -₹ {obj.Price}");
            Console.ReadLine();
        }
    }
}
