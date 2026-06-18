using System;
namespace VehiclesCollectionConsoleApp;


public class Motorboat : Vehicle, ISwimmable
{
    public Motorboat(string name, string maker, int maxSpeed, int passengerCapacity) 
        : base(name, maker, maxSpeed, passengerCapacity, "Spalinowy ") { }

    public void Swim()
    {
        Console.WriteLine("Pływanie");
    }

    public override void Move()
    {
        Swim();
    }

    public override string Capability()
    {
        return " Pływa po wodzie z duzą szybkością";
    }
}