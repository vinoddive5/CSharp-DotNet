using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccount
{
    internal class Program
    {
        class BankAccount
        {
            long AccountNumber;
            string AccountHolderName;
            double Balance;

            public BankAccount(long number, string name, double balance)
            {
                AccountNumber = number;
                AccountHolderName = name;
                Balance = balance;
            }

            public void Display()
            {
                Console.WriteLine("Account Number: " + AccountNumber);
                Console.WriteLine("Account Holder Name: " + AccountHolderName);
                Console.WriteLine("Balance: " + Balance);
            }

            static void Main(string[] args)
            {
                BankAccount obj = new BankAccount(1234567890, "Vinod", 50000);

                obj.Display();

                Console.ReadLine();
            }
        }
    }
}
