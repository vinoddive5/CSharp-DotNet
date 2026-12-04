using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentResult
{
    internal class Program
    { 
   
    class Student
    {
        public int RollNo;
        public string Name;
        public int English;
        public int Maths;
        public int Science;
        public int History;
        public int Computer;

        int Total;
        double Percentage;
        string Grade;

        public void CalculateTotal()
        {
            Total = English + Maths + Science + History + Computer;
        }

        public void CalculatePercentage()
        {
            Percentage = Total / 5.0;
        }

        public void CalculateGrade()
        {
            if (Percentage >= 90)
            {
                Grade = "A+";
            }
            else if (Percentage >= 75)
            {
                Grade = "A";
            }
            else if (Percentage >= 60)
            {
                Grade = "B";
            }
            else if (Percentage >= 35)
            {
                Grade = "C";
            }
            else
            {
                Grade = "Fail";
            }
        }

        public void DisplayResult()
        {
            Console.WriteLine("----- Student Result -----");
            Console.WriteLine($"Roll No: {RollNo}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Total Marks: {Total}/500");
            Console.WriteLine($"Percentage: {Percentage:F2}%");
            Console.WriteLine($"Grade: {Grade}");
        }

        static void Main(string[] args)
        {
            Student obj = new Student();

            obj.RollNo = 101;
            obj.Name = "Vinod";
            obj.English = 85;
            obj.Maths = 90;
            obj.Science = 80;
            obj.History = 75;
            obj.Computer = 90;

            obj.CalculateTotal();
            obj.CalculatePercentage();
            obj.CalculateGrade();
            obj.DisplayResult();

            Console.ReadLine();
        }
    }
}
}
