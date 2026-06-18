namespace VehiclesCollectionConsoleApp;

    public abstract class Vehicle
    {
        public string Name { get; protected set; }
        public string Maker { get; protected set; }
        public int MaxSpeed { get; protected set; }
        public int PassengerCapacity { get; protected set; }
        public string DriveType { get; protected set; }

        public Vehicle(string name, string maker, int maxSpeed, int passengerCapacity, string driveType)
        {
            Name = name;
            Maker = maker;
            MaxSpeed = maxSpeed;
            PassengerCapacity = passengerCapacity;
            DriveType = driveType;
        }

        
        public abstract void Move();

        
        public virtual string Capability()
        {
            return "- przemieszcza się\n";
        }

        
        public override string ToString()
        {
            return $"Nazwa: {Name}\n" +
                   $"Producent: {Maker}\n" +
                   $"Typ napędu: {DriveType}\n" +
                   $"Maksymalna prędkość: {MaxSpeed} km/h\n" +
                   $"Liczba pasażerów: {PassengerCapacity}\n" +
                   $"Możliwości:\n{Capability()}";
        }
    
    }