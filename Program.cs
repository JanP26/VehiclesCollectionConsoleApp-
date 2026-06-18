using System;

namespace VehiclesCollectionConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            List<Vehicle> vehicles = new List<Vehicle>();

            vehicles.Add(new Car("Alfa Romeo Giulia", "Alfa Romeo", 240, 5));
            vehicles.Add(new Bicycle("E-bike", "Kross", 25, 1));
            vehicles.Add(new Plane("Boeing 737", "Boeing", 850, 180));
            vehicles.Add(new AmphibiousVehicle("Amfibia wojskowa", "AmphiCorp", 120, 4));
            vehicles.Add(new AmphibiousAircraft("Wodnosamolot", "Cessna", 300, 6));
            vehicles.Add(new Motorboat("Motorówka sportowa", "Yamaha", 100, 6));

            
            foreach (Vehicle vehicle in vehicles)
            {
                
                Console.WriteLine(vehicle);
                
                Console.WriteLine("Sposób przemieszczania się:");
                vehicle.Move();
                
                Console.WriteLine("------------------------------------------");
            }

           
        }
    }
}