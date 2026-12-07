using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeDetails
{
    internal class Program
    {
        class Employee
        {
            int EmployeeId;
            string Name;
            double Salary;

            public Employee(int id, string name, double salary)
            {
                EmployeeId = id;
                Name = name;
                Salary = salary;
            }

            public void Display()
            {
                Console.WriteLine("Employee ID: " + EmployeeId);
                Console.WriteLine("Employee Name: " + Name);
                Console.WriteLine("Employee Salary: " + Salary);
            }

            static void Main(string[] args)
            {
                Employee obj = new Employee(101, "Urvashi", 25000);

                obj.Display();

                Console.ReadLine();
            }
        }
    }
}
