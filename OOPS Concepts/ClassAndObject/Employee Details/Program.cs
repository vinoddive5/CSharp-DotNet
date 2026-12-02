using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Details
{
    internal class Program
    {
        class Employee
        { 
            public int EmployeeId;
            public string EmployeeName;
            public double Salary;

        }
        static void Main(string[] args)
        {
            Employee obj = new Employee();
            obj.EmployeeId = 101;
            obj.EmployeeName = "Vinod";
            obj.Salary = 50000;

            Console.WriteLine($"--- Employee Details --- \nEmployee Id {obj.EmployeeId} \nEmployee Name {obj.EmployeeName} \nEmployee Salary {obj.Salary}\n");
            Console.ReadLine();
        }
    }
}
