using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarDetails
{
    internal class Program
    {
        class Car
        {
            string Brand;
            string Model;
            double Price;

            public Car(string brand, string model, double price)
            {
                Brand = brand;
                Model = model;
                Price = price;
            }

            public void Display()
            {
                Console.WriteLine("Car Brand: " + Brand);
                Console.WriteLine("Car Model: " + Model);
                Console.WriteLine("Car Price: " + Price);
            }

            static void Main(string[] args)
            {
                Car obj = new Car("Tata", "Nexon", 1200000);

                obj.Display();

                Console.ReadLine();
            }
        }
    }
}
