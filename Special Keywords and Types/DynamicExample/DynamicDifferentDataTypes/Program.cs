using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamicDifferentDataTypes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            dynamic Rollno = 101;
            dynamic Name = "Urvashi";
            dynamic Percentage = 95.5;
            dynamic Grade = 'A';
            dynamic attendance = true;


            Console.WriteLine("---------------------------------------------- Student Details -------------");
            Console.WriteLine($"Rollno -- {Rollno}                         Data Type is => {Rollno.GetType()}");
            Console.WriteLine($"Name -- {Name}                             Data Type is => {Name.GetType()}"  );
            Console.WriteLine($"Percentage -- {Percentage}%                Data Type is => {Percentage.GetType()}");
            Console.WriteLine($"Grade -- {Grade}                           Data Type is => {Grade.GetType()}" );
            Console.WriteLine($"attendance -- {attendance}                 Data Type is => {attendance.GetType()}");
            Console.WriteLine("-----------------------------------------------------------------------------");


            Console.ReadLine();

        }
    }
}
