using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Details
{
    internal class Program
    {
        class Student
        {

            public int RollNo;
            public string Name;
            public double Percentage;

        }
        static void Main(string[] args)
        {
            Student obj = new Student();
            obj.RollNo = 101;
            obj.Name = "Bhushan";
            obj.Percentage = 80;

            Console.WriteLine($"---Student Details--- \nRoll No:- {obj.RollNo} \nName:- {obj.Name} \nPercentage:- {obj.Percentage} ");
            Console.ReadLine();
        }
    }
}
