using System;
namespace VehiclesCollectionConsoleApp;


public class AmphibiousAircraft : Vehicle, IFlyable, ISwimmable
{
    public AmphibiousAircraft(string name, string maker, int maxSpeed, int passengerCapacity) 
        : base(name, maker, maxSpeed, passengerCapacity, "Śmigłowy") { }

    public void Fly()
    {
        Console.WriteLine("Latanie");
    }

    public void Swim()
    {
        Console.WriteLine("Pływanie");
    }

    public override void Move()
    {
        Swim();
        Fly();
    }

    public override string Capability()
    {
        return " Lata nad wyspą i woduje na morzu";
    }
}