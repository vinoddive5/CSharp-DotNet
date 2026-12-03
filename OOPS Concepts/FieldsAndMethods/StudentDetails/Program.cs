using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentDetails
{
    internal class Program
    {
        class Student
        {
            public int Rollno;
            public string Name;
            public double Percentage;

            public void DisplayDetails()
            {
                Console.WriteLine($"--- Student Details --- \nRollNo - {Rollno}\nName - {Name}\nPercentage - {Percentage}%");
            }
        }
        static void Main(string[] args)
        {
            Student obj = new Student();
            obj.Rollno = 101;
            obj.Name = "Vinod";
            obj.Percentage = 85.5;

            obj.DisplayDetails();

            Console.ReadLine();
        }

        
    }
}
