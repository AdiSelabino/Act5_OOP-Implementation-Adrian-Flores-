using System;

namespace Act5_OOP_Implementation____Adrian_Flores_
{
    internal class Student
    {
        public string Name { get; set; }
        public int Grade { get; set; }
        public string Section { get; set; }

        public void DisplayInfo()
        {
            Console.WriteLine("Student Name: " + Name);
            Console.WriteLine("Grade: " + Grade);
            Console.WriteLine("Section: " + Section);
        }

        public void Study()
        {
            Console.WriteLine($"{Name} is studying...");
        }

        public void TakeExam()
        {
            Console.WriteLine($"{Name} is taking an exam.");
        }
    }
}
