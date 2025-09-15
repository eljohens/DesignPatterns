using System;
// ----------------------------------------
// Abstract base class for all Vehicles
// ----------------------------------------
public abstract class Vehicle
{
    public string Model { get; set; }
    public string Type { get; set; }   // Gasoline, Diesel, Electric
    public string Body { get; set; }
    public string Color { get; set; }

    // Common behavior but abstract because each engine type handles it differently
    public abstract void Start();
    public abstract void Accelerate();
    public abstract void Brake();
    public abstract void Refuel(); // For electric, this will be adapted (Recharge)
}

// ----------------------------------------
// Gasoline car implementation
// ----------------------------------------
public class GasolineCar : Vehicle
{
    public override void Start()
    {
        Console.WriteLine($"{Model} ({Type}) -> Checking gasoline tank... Engine started!");
    }

    public override void Accelerate()
    {
        Console.WriteLine($"{Model} -> Accelerating with gasoline power!");
    }

    public override void Brake()
    {
        Console.WriteLine($"{Model} -> Brakes applied.");
    }

    public override void Refuel()
    {
        Console.WriteLine($"{Model} -> Filling the gasoline tank.");
    }
}

// ----------------------------------------
// Diesel car implementation
// ----------------------------------------
public class DieselCar : Vehicle
{
    public override void Start()
    {
        Console.WriteLine($"{Model} ({Type}) -> Checking diesel tank... Engine started!");
    }

    public override void Accelerate()
    {
        Console.WriteLine($"{Model} -> Accelerating with diesel power!");
    }

    public override void Brake()
    {
        Console.WriteLine($"{Model} -> Brakes applied.");
    }

    public override void Refuel()
    {
        Console.WriteLine($"{Model} -> Filling the diesel tank.");
    }
}

// ----------------------------------------
// New electric car system (different interface, not compatible with Vehicle directly)
// ----------------------------------------
public class ElectricCarSystem
{
    private int _batteryLevel;

    public ElectricCarSystem()
    {
        _batteryLevel = 100; // Full battery at creation
    }

    public void PowerOn()
    {
        if (_batteryLevel > 0)
            Console.WriteLine($"Electric Car -> Battery OK ({_batteryLevel}%). Powering on silently ⚡");
        else
            Console.WriteLine("Electric Car -> Battery empty! Cannot start.");
    }

    public void Move()
    {
        Console.WriteLine("Electric Car -> Smooth acceleration with instant torque.");
    }

    public void Stop()
    {
        Console.WriteLine("Electric Car -> Brakes applied, energy regenerated.");
    }

    public void Recharge(int percent)
    {
        _batteryLevel = Math.Min(100, _batteryLevel + percent);
        Console.WriteLine($"Electric Car -> Charging... Battery now at {_batteryLevel}%.");
    }
}

// ----------------------------------------
// Adapter to make ElectricCarSystem compatible with Vehicle
// ----------------------------------------
public class ElectricCarAdapter : Vehicle
{
    private readonly ElectricCarSystem _electricCar;

    public ElectricCarAdapter(string model, string body, string color)
    {
        Model = model;
        Type = "Electric";
        Body = body;
        Color = color;

        _electricCar = new ElectricCarSystem();
    }

    public override void Start()
    {
        _electricCar.PowerOn();
    }

    public override void Accelerate()
    {
        _electricCar.Move();
    }

    public override void Brake()
    {
        _electricCar.Stop();
    }

    public override void Refuel()
    {
        // Instead of "Refuel" we adapt to "Recharge"
        _electricCar.Recharge(30); // Recharge 30% for demo
    }
}

// ----------------------------------------
// Demonstration
// ----------------------------------------
public class Adapter
{
    public static void Demonstration()
    {
        Console.WriteLine("Structural -> Adapter Pattern");
        Console.WriteLine();

        // Old system cars
        Vehicle gasCar = new GasolineCar
        {
            Model = "Sedan X",
            Type = "Gasoline",
            Body = "Sedan",
            Color = "Red"
        };

        Vehicle dieselCar = new DieselCar
        {
            Model = "Truck Y",
            Type = "Diesel",
            Body = "Pickup",
            Color = "Black"
        };

        // New system car (Electric) using Adapter
        Vehicle electricCar = new ElectricCarAdapter("Model E", "Hatchback", "Blue");

        // Simulating usage
        Console.WriteLine("\n--- Gasoline Car ---");
        gasCar.Start();
        gasCar.Accelerate();
        gasCar.Brake();
        gasCar.Refuel();

        Console.WriteLine("\n--- Diesel Car ---");
        dieselCar.Start();
        dieselCar.Accelerate();
        dieselCar.Brake();
        dieselCar.Refuel();

        Console.WriteLine("\n--- Electric Car (through Adapter) ---");
        electricCar.Start();
        electricCar.Accelerate();
        electricCar.Brake();
        electricCar.Refuel();

        Console.WriteLine("\nAll cars used seamlessly thanks to the Adapter pattern!");
    }
}
