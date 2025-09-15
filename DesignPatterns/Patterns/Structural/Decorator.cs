using System;

// ----------------------------------------
// Component interface (what all "drinks" must implement)
// ----------------------------------------
public interface ICoffee
{
    string GetDescription();
    double GetCost();
}

// ----------------------------------------
// Concrete Component (the base product)
// ----------------------------------------
public class SimpleCoffee : ICoffee
{
    public string GetDescription() => "Simple Coffee";
    public double GetCost() => 2.0; // base cost
}

// ----------------------------------------
// Base Decorator (wraps an ICoffee)
// ----------------------------------------
public abstract class CoffeeDecorator : ICoffee
{
    protected readonly ICoffee _coffee;

    protected CoffeeDecorator(ICoffee coffee)
    {
        _coffee = coffee;
    }

    public virtual string GetDescription()
    {
        return _coffee.GetDescription();
    }

    public virtual double GetCost()
    {
        return _coffee.GetCost();
    }
}

// ----------------------------------------
// Concrete Decorators (add new behavior)
// ----------------------------------------

public class MilkDecorator : CoffeeDecorator
{
    public MilkDecorator(ICoffee coffee) : base(coffee) { }

    public override string GetDescription()
    {
        return _coffee.GetDescription() + ", Milk";
    }

    public override double GetCost()
    {
        return _coffee.GetCost() + 0.5;
    }
}

public class SugarDecorator : CoffeeDecorator
{
    public SugarDecorator(ICoffee coffee) : base(coffee) { }

    public override string GetDescription()
    {
        return _coffee.GetDescription() + ", Sugar";
    }

    public override double GetCost()
    {
        return _coffee.GetCost() + 0.2;
    }
}

public class ChocolateDecorator : CoffeeDecorator
{
    public ChocolateDecorator(ICoffee coffee) : base(coffee) { }

    public override string GetDescription()
    {
        return _coffee.GetDescription() + ", Chocolate";
    }

    public override double GetCost()
    {
        return _coffee.GetCost() + 0.7;
    }
}

// ----------------------------------------
// Demonstration
// ----------------------------------------
public class Decorator
{
    public static void Demonstration()
    {
        Console.WriteLine("Structural -> Decorator Pattern");
        Console.WriteLine();

        // Start with a simple coffee
        ICoffee coffee = new SimpleCoffee();
        Console.WriteLine($"{coffee.GetDescription()} -> ${coffee.GetCost()}");

        // Add milk
        coffee = new MilkDecorator(coffee);
        Console.WriteLine($"{coffee.GetDescription()} -> ${coffee.GetCost()}");

        // Add sugar
        coffee = new SugarDecorator(coffee);
        Console.WriteLine($"{coffee.GetDescription()} -> ${coffee.GetCost()}");

        // Add chocolate
        coffee = new ChocolateDecorator(coffee);
        Console.WriteLine($"{coffee.GetDescription()} -> ${coffee.GetCost()}");

        Console.WriteLine("\nFinal order prepared with layered decorators!");
    }
}
