using System;
namespace VehiclesCollectionConsoleApp;

public class Plane : Vehicle, IFlyable
{
    public Plane(string name, string maker, int maxSpeed, int passengerCapacity) 
        : base(name, maker, maxSpeed, passengerCapacity, "Odrzutowy") { }

    public void Fly()
    {
        Console.WriteLine("Latanie.");
    }

    public override void Move()
    {
        Fly();
    }

    public override string Capability()
    {
        return " Lata w powietrzu na róznych wysokościach";
    }
}