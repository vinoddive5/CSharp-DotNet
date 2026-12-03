using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeSalary
{
    internal class Program
    {
        class Employee
        {
            public int EmployeeId;
            public string EmployeeName;
            public double Salary;

            public void DisplaySalary()
            {
                Console.WriteLine($"--- Employee Details --- \nEmployee Id - {EmployeeId}\nEmployee Name - {EmployeeName}\nSalary - {Salary}");
            }
        }
        static void Main(string[] args)
        {
            Employee obj = new Employee();
            obj.EmployeeId = 111;
            obj.EmployeeName = "Vinod";
            obj.Salary = 25000;

            obj.DisplaySalary();
            Console.ReadLine();

        }
    }
}
