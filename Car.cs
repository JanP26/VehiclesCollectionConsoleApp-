using System;

namespace VehiclesCollectionConsoleApp
{
    
    public class Car : Vehicle, IDrivable
    {
        public Car(string name, string maker, int maxSpeed, int passengerCapacity,
            string driveType = "Spalinowy")
            : base(name, maker, maxSpeed, passengerCapacity, driveType)
        {
        }

        public void Drive()
        {
            Console.WriteLine("Jeźdźenie na kołach.");
        }

        public override void Move()
        {
            Drive();
        }

        public override string Capability()
        {
            return "Porusza się po utwardzonych drogach(aslfat,szutr).";
        }
    }

}    