using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Act5_OOP_Implementation____Adrian_Flores_
{
    internal class Car
    {
        public string Color { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Speed { get; set; }
    

        public void DisplayInfo()
        {
            Console.WriteLine("Car 1: " + Model);
            Console.WriteLine("Brand of Car 1 : " + Brand);
            Console.WriteLine("Speed of Car 1 :" + Speed);


        }

        public void Start()
        {
            Console.WriteLine($"{Brand} {Model} Started");
            Speed = 1;
        }
        public void Accelerate ()
        {
            Console.WriteLine("Accelerating.....");
        }

        public void Stop()
        {
            if (Speed > 0)
            {
                Console.WriteLine($"{Brand} {Model} Stopped");
                Speed = 0;
            }
            else
            {
                Console.WriteLine("ERROR: Already Stopped!");
            }
        }
    }
}

