using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccount
{
    internal class Program
    {
        class Account
        {
            public long AccountNumber;
            public string AccoutHolderName;
            public double Balance;


            public Account()
            {
                Console.WriteLine("Enter Account Number: ");
                AccountNumber = long.Parse(Console.ReadLine());

                Console.WriteLine("Enter Account Holder Name: ");
                AccoutHolderName = Console.ReadLine();

                Console.WriteLine("Enter Account Balance: ");
                Balance = double.Parse(Console.ReadLine());
            }

            public void Display()
            {
                Console.WriteLine("Account Number: " + AccountNumber);
                Console.WriteLine("Account Holder Name: " + AccoutHolderName);
                Console.WriteLine("Account Balance: " + Balance);

            }
        }
        static void Main(string[] args)
        {
            Account obj = new Account();
            obj.Display();

            Console.ReadLine();
        }
    }
}
