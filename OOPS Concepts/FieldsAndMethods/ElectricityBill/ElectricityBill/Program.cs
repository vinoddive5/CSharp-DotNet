using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricityBill
{
    internal class Program
    {
        class ElectricityBill
        {
            public string ConsumerName;
            public int ConsumerId;
            public int Units;

            double BillAmount;

            public void CalculateBill()
            {
                if (Units <= 100)
                {
                    BillAmount = Units * 2;
                }
                else if (Units <= 200)
                {
                    BillAmount = (100 * 2) + ((Units - 100) * 3);
                }
                else
                {
                    BillAmount = (100 * 2) + (100 * 3) + ((Units - 200) * 5);
                }
            }

            public void DisplayBill()
            {
                Console.WriteLine("--- Electricity Bill ---");
                Console.WriteLine($"Consumer Name: {ConsumerName}");
                Console.WriteLine($"Consumer ID: {ConsumerId}");
                Console.WriteLine($"Units Consumed: {Units}");
                Console.WriteLine($"Total Electricity Bill: ${BillAmount}");
            }
        }

     static void Main(string[] args)
     {
          ElectricityBill obj = new ElectricityBill();

          obj.ConsumerName = "Vinod";
          obj.ConsumerId = 101;
          obj.Units = 250;

          obj.CalculateBill();
          obj.DisplayBill();

           Console.ReadLine();
         }
     }
}
