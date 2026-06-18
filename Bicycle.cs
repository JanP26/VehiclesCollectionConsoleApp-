using System;
namespace VehiclesCollectionConsoleApp;

public class Bicycle : Vehicle, IDrivable
{
    public Bicycle(string name, string maker, int maxSpeed, int passengerCapacity ) 
        : base(name, maker, maxSpeed, passengerCapacity, "Nożny / Elektryczny") { }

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
        return " Porusza się po utwardzonych drogacha i ściezkach rowerowych";
    }
}