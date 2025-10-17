using System;


namespace Act5_OOP_Implementation____Adrian_Flores_
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Dog dog1 = new Dog { Name = "Buddy", Breed = "Labrador", Age = 3 };
            dog1.DisplayInfo();
            dog1.Bark();
            Console.WriteLine();

            
            Student student1 = new Student { Name = "Alice", Grade = 10, Section = "A" };
            student1.DisplayInfo();
            student1.Study();
            Console.WriteLine();

            
            Book book1 = new Book { Title = "The Hobbit", Author = "J.R.R. Tolkien", Pages = 300 };
            book1.DisplayInfo();
            book1.Read();
            Console.WriteLine();

            
            MobilePhone phone1 = new MobilePhone { Model = "iPhone 13", Brand = "Apple", BatteryLevel = 60 };
            phone1.DisplayInfo();
            phone1.Call();
            phone1.Charge();
            Console.WriteLine();

            
            Car car1 = new Car { Model = "Supercar", Brand = "Lamborghini", Speed = 0 };
            car1.DisplayInfo();
            car1.Start();
            Console.WriteLine("Current speed: " + car1.Speed);
            car1.Accelerate();
            car1.Stop();
            Console.WriteLine("Current speed: " + car1.Speed);
        }
    }
}

