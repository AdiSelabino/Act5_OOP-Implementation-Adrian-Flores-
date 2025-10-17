using System;

namespace Act5_OOP_Implementation____Adrian_Flores_
{
    internal class Dog
    {
        public string Name { get; set; }
        public string Breed { get; set; }
        public int Age { get; set; }

        public void DisplayInfo()
        {
            Console.WriteLine("Dog Name: " + Name);
            Console.WriteLine("Breed: " + Breed);
            Console.WriteLine("Age: " + Age);
        }

        public void Bark()
        {
            Console.WriteLine($"{Name} is barking!");
        }

        public void Sleep()
        {
            Console.WriteLine($"{Name} is sleeping.");
        }
    }
}