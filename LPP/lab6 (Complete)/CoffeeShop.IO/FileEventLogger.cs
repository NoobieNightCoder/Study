using CoffeeShop.Core;

namespace CoffeeShop.IO;

public class FileEventLogger : IEventLogger, IDisposable
{
    private readonly StreamWriter _writer;
    private readonly object _lock = new();

    public FileEventLogger(string path)
    {
        _writer = new StreamWriter(path, append: false) { AutoFlush = true };
    }

    public void Log(string message)
    {
        lock (_lock)
        {
            _writer.WriteLine(LogFormatter.Format(message));
        }
    }

    public void Dispose()
    {
        _writer.Dispose();
    }
}
