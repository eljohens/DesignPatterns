// Interface: defines only the contract (no implementation here).
// This is perfect when we want flexibility: different pizzas will implement
// their own way to Prepare() and Bake().
public interface IPizzaActions
{
    void Prepare();
    void Bake();
}


// Abstract class: provides shared attributes and logic.
// All pizzas will inherit these common properties and methods.
// This avoids code duplication and keeps consistency.
public abstract class PizzaBase : IPizzaActions
{
    public abstract string Name { get; } // Each pizza will define its name
    public string Size { get; protected set; }
    public string CheeseType { get; protected set; }

    public PizzaBase(string size, string cheeseType)
    {
        Size = size;
        CheeseType = cheeseType;
    }

    // Abstract methods -> force child classes to provide their own implementation.
    public abstract void Prepare();
    public abstract void Bake();

    // Virtual method with default implementation.
    // Child classes may override if they need special behavior.
    public virtual void Box()
    {
        Console.WriteLine("Boxing pizza in standard recyclable box.");
    }

    // -------------------------------
    // NOTE: Important explanation:
    // "It is not that abstract class is outdated, each one has its place.
    // In modern .NET design, I prefer interface when I want a flexible contract
    // that can be implemented across multiple different classes.
    // But if classes share logic or common state, an abstract class is the better option.
    // In the pizza example, if all pizzas are very different, interface is enough.
    // If they share a lot of code (like same boxing rules), abstract class is more practical."
    // -------------------------------
}




// Concrete class: inherits common properties from PizzaBase
// and implements the abstract methods (Prepare, Bake).
public class NapolitanPizza : PizzaBase
{
    public override string Name => "Napolitan Pizza";

    public NapolitanPizza(string size, string cheeseType)
        : base(size, cheeseType) { }

    public override void Prepare()
    {
        Console.WriteLine($"Preparing {Size} {Name} with {CheeseType} cheese and fresh tomato sauce...");
    }

    public override void Bake()
    {
        Console.WriteLine("Baking at 250°C for 10 minutes in a stone oven...");
    }
}


public class SupremePizza : PizzaBase
{
    public override string Name => "Supreme Pizza";

    public SupremePizza(string size, string cheeseType) 
        : base(size, cheeseType) {}

    public override void Prepare()
    {
        Console.WriteLine($"Preparing {Size} {Name} with {CheeseType} cheese, pepperoni, olives, and peppers...");
    }

    public override void Bake()
    {
        Console.WriteLine("Baking at 230°C for 12 minutes with extra toppings...");
    }

    // Example of overriding the Box method (optional)
    public override void Box()
    {
        Console.WriteLine("Boxing pizza with Supreme branded label.");
    }
}


public class CheesePizza : PizzaBase
{
    public override string Name => "Cheese Pizza";

    public CheesePizza(string size, string cheeseType) 
        : base(size, cheeseType) {}

    public override void Prepare()
    {
        Console.WriteLine($"Preparing {Size} {Name} with triple {CheeseType} cheese...");
    }

    public override void Bake()
    {
        Console.WriteLine("Baking at 200°C for 8 minutes...");
    }
}



// The Factory: encapsulates the logic of deciding which Pizza to create.
// The client never directly calls 'new NapolitanPizza()', it just requests it
// through this factory method.
public static class PizzaFactory
{
    public static PizzaBase CreatePizza(string type, string size, string cheeseType)
    {
        return type.ToLower() switch
        {
            "napolitan" => new NapolitanPizza(size, cheeseType),
            "supreme" => new SupremePizza(size, cheeseType),
            "cheese" => new CheesePizza(size, cheeseType),
            _ => throw new ArgumentException("Invalid pizza type!")
        };
    }
}




class FactoryMethod
{
    public static void Demonstration()
    {
        Console.WriteLine("🍕 Welcome to the Abstract + Interface Pizzeria!");
        Console.Write("Which pizza do you want? (napolitan / supreme / cheese): ");
        string type = Console.ReadLine() ?? "cheese";

        Console.Write("Select size (Small / Medium / Large): ");
        string size = Console.ReadLine() ?? "Medium";

        Console.Write("Select cheese type (Mozzarella / Cheddar / Parmesan): ");
        string cheese = Console.ReadLine() ?? "Mozzarella";

        // Client calls the factory instead of creating the pizza directly.
        PizzaBase pizza = PizzaFactory.CreatePizza(type, size, cheese);

        Console.WriteLine($"\n--- Making your {pizza.Name} ---");
        pizza.Prepare(); // Polymorphism: each pizza does it differently
        pizza.Bake();    // Polymorphism: each pizza does it differently
        pizza.Box();     // Common logic (from abstract class) or overridden

        Console.WriteLine($"\n✅ Your {pizza.Size} {pizza.Name} with {pizza.CheeseType} cheese is ready!");
    }
}
