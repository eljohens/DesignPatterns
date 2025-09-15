using System;
using System.Collections.Generic;


// ----------------------------------------
// Strategy Interface
// ----------------------------------------
public interface IRouteStrategy
{
    void BuildRoute(string start, string end);
}

// ----------------------------------------
// Concrete Strategies
// ----------------------------------------

public class CarRoute : IRouteStrategy
{
    public void BuildRoute(string start, string end)
    {
        Console.WriteLine($"Building route from {start} to {end} by CAR (using highways and main roads).");
    }
}

public class BikeRoute : IRouteStrategy
{
    public void BuildRoute(string start, string end)
    {
        Console.WriteLine($"Building route from {start} to {end} by BIKE (avoiding highways, preferring bike lanes).");
    }
}

public class WalkRoute : IRouteStrategy
{
    public void BuildRoute(string start, string end)
    {
        Console.WriteLine($"Building route from {start} to {end} by WALK (using sidewalks and pedestrian paths).");
    }
}

// ----------------------------------------
// Context
// ----------------------------------------
public class NavigationApp
{
    private IRouteStrategy _strategy;

    public NavigationApp(IRouteStrategy strategy)
    {
        _strategy = strategy;
    }

    // Allow switching strategies at runtime
    public void SetStrategy(IRouteStrategy strategy)
    {
        _strategy = strategy;
    }

    // Execute the chosen strategy
    public void BuildRoute(string start, string end)
    {
        _strategy.BuildRoute(start, end);
    }
}

// ----------------------------------------
// Demonstration
// ----------------------------------------
public class Strategy
{
    public static void Demonstration()
    {
        Console.WriteLine("Behavioral -> Strategy Pattern");
        Console.WriteLine();

        string start = "Home";
        string end = "Office";

        // Start with Car strategy
        var app = new NavigationApp(new CarRoute());
        app.BuildRoute(start, end);

        // Switch to Bike strategy
        app.SetStrategy(new BikeRoute());
        app.BuildRoute(start, end);

        // Switch to Walk strategy
        app.SetStrategy(new WalkRoute());
        app.BuildRoute(start, end);
    }
}

