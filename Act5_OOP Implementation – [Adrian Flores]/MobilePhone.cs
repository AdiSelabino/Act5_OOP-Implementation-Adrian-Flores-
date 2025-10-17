using System;

namespace Act5_OOP_Implementation____Adrian_Flores_
{
    internal class MobilePhone
    {
        public string Model { get; set; }
        public string Brand { get; set; }
        public int BatteryLevel { get; set; }

        public void DisplayInfo()
        {
            Console.WriteLine("Phone Model: " + Model);
            Console.WriteLine("Brand: " + Brand);
            Console.WriteLine("Battery: " + BatteryLevel + "%");
        }

        public void Call()
        {
            Console.WriteLine($"{Brand} {Model} is calling someone...");
        }

        public void Charge()
        {
            BatteryLevel += 20;
            if (BatteryLevel > 100) BatteryLevel = 100;
            Console.WriteLine($"{Brand} {Model} charged. Battery: {BatteryLevel}%");
        }
    }
}