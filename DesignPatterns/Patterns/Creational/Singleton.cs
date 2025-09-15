using System;

// Sealed class -> no one can inherit from this class
// Ensures the uniqueness of the instance
public sealed class SystemClock
{
    // Lazy<T> -> guarantees thread safety and deferred initialization
    // The SystemClock instance will only be created the first time it’s accessed
    private static readonly Lazy<SystemClock> _instance =
        new Lazy<SystemClock>(() => new SystemClock());

    // Private constructor prevents creating instances from outside
    private SystemClock()
    {
        // Imagine this as the OS loading the clock when booting
        _bootTime = DateTime.Now;
    }

    // Singleton instance accessor
    public static SystemClock Instance => _instance.Value;

    // Keeps the moment the clock was "booted"
    private readonly DateTime _bootTime;

    // Method to get the current system time
    public string GetCurrentTime()
    {
        return DateTime.Now.ToString("HH:mm:ss");
    }

    // Method to get when the system clock was initialized
    public string GetBootTime()
    {
        return _bootTime.ToString("HH:mm:ss");
    }
}

public class Singleton
{
    public static void Demonstration()
    {
        Console.WriteLine("Creational -> Singleton");
        Console.WriteLine();

        // Access the clock multiple times
        var clock1 = SystemClock.Instance;
        var clock2 = SystemClock.Instance;

        Console.WriteLine($"System booted at: {clock1.GetBootTime()}");
        Console.WriteLine($"Current Time: {clock1.GetCurrentTime()}");
        Console.WriteLine($"Current Time (second call): {clock2.GetCurrentTime()}");

        // Demonstrating that both variables point to the same object
        Console.WriteLine(clock1 == clock2
            ? "Both references point to the SAME system clock (singleton works)."
            : "Oops, something went wrong!");
    }
}
