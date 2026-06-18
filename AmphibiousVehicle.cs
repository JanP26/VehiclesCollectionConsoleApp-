using System;
namespace VehiclesCollectionConsoleApp;


public class AmphibiousVehicle : Vehicle, IDrivable, ISwimmable
{
    public AmphibiousVehicle(string name, string maker, int maxSpeed, int passengerCapacity) 
        : base(name, maker, maxSpeed, passengerCapacity, "Spalinowy / Wodny") { }

    public void Drive()
    {
        Console.WriteLine("Jeźdźenie na kołach.");
    }

    public void Swim()
    {
        Console.WriteLine("Pływanie");
    }

    public override void Move()
    {
        Drive();
        Swim();
    }

    public override string Capability()
    {
        return " Jeździ po bezdrozach i pływa po jeziorze";
    }
}
