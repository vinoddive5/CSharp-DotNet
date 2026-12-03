using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Grade
{
    internal class Program
    {
        class Student
        {
            public int RollNo;
            public string Name;
            public int Maths;
            public int English;
            public int Science;

            int total;
            double percentage;

            public void CalcTotal()
            {
                total = Maths + English + Science;
            }

            public void CalcPer()
            {
                 percentage = total / 3.0;
            }

            public void Result()
            {
                Console.WriteLine("--- Student Result --- ");
                Console.WriteLine($"RollNo - {RollNo}\nName - {Name}\nTotal Marks - {total}\nPercentage - {percentage:F2}%");
            }
        }
        static void Main(string[] args)
        {
            Student obj = new Student();
            obj.RollNo = int.Parse(Console.ReadLine());
            obj.Name = Console.ReadLine();
            obj.Maths = int.Parse(Console.ReadLine());
            obj.English = int.Parse(Console.ReadLine());
            obj.Science = int.Parse(Console.ReadLine());

            obj.CalcTotal();
            obj.CalcPer();
            obj.Result();

            Console.ReadLine();
        }
    }
}
