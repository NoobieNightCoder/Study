using CoffeeShop.Core;

namespace CoffeeShop.IO;

public class CompositeEventLogger : IEventLogger
{
    private readonly List<IEventLogger> _loggers;

    public CompositeEventLogger(params IEventLogger[] loggers)
    {
        _loggers = loggers.ToList();
    }

    public void Log(string message)
    {
        foreach (var logger in _loggers)
            logger.Log(message);
    }
}
