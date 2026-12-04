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
            public double Balance;

            public void DepositMoney(double amount)
            {
                Balance = Balance + amount;
                Console.WriteLine($"Deposited Amount: {amount}");
            }

            public void WithdrawMoney(double amount)
            {
                if (amount <= Balance)
                {
                    Balance = Balance - amount;
                    Console.WriteLine($"Withdrawn Amount: {amount}");
                }
                else
                {
                    Console.WriteLine("Insufficient Balance!");
                }
            }

            public void Display()
            {
                Console.WriteLine($"Available Balance: {Balance}");
            }
        }

    
        static void Main(string[] args)
        {
             BankAccount obj = new BankAccount();

             obj.Balance = 20000;

             obj.DepositMoney(10010);
             obj.WithdrawMoney(5000);

             obj.Display();

             Console.ReadLine();
            }
        }
}
