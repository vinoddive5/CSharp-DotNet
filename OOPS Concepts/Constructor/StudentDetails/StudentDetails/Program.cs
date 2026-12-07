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
            int StudentId;
            string Name;
            int Age;

            public Student(int id, string name, int age)
            {
                StudentId = id;
                Name = name;
                Age = age;
            }

            public void Display()
            {
                Console.WriteLine("Student ID: " + StudentId);
                Console.WriteLine("Student Name: " + Name);
                Console.WriteLine("Student Age: " + Age);
            }

            static void Main(string[] args)
            {
                Student obj = new Student(101, "Vinod", 22);

                obj.Display();

                Console.ReadLine();
            }
        }
    }
}
