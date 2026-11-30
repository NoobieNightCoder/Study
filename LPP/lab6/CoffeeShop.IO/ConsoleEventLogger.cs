using CoffeeShop.Core;

namespace CoffeeShop.IO;

public class ConsoleEventLogger : IEventLogger
{
    private readonly object _lock = new();

    public void Log(string message)
    {
        lock (_lock)
        {
            Console.WriteLine(LogFormatter.Format(message));
        }
    }
}
