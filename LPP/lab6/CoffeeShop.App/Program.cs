using System.Text;
using CoffeeShop.Core;
using CoffeeShop.IO;

namespace CoffeeShop.App;

public enum ProgramCode
{
    Ok,
    ConfigError,
    FileError,
    UnknownError
}

public static class Program
{
    private const string LogFileName = "coffeeshop_log.txt";
    private const string ConfigName = "config.json";

    public static async Task<int> Main()
    {
        try
        {
            string configPath = Path.Combine(AppContext.BaseDirectory, ConfigName);

            var settings = new SettingsLoader().Load(configPath);

            var errors = settings.Validate();
            if (errors.Count > 0)
            {
                Console.WriteLine("Ошибки в конфигурации:");
                errors.ForEach(error => Console.WriteLine("  - " + error));
                return (int)ProgramCode.ConfigError;
            }

            int baristaCount = ConsoleInput.ReadBaristaCount(Cafe.MinBaristaCount, Cafe.MaxBaristaCount);

            using var fileLogger = new FileEventLogger(LogFileName);
            var logger = new CompositeEventLogger(new ConsoleEventLogger(), fileLogger);

            var shop = new Cafe(settings, baristaCount, logger);
            var statistics = await shop.RunAsync();

            StatisticsPrinter.Print(statistics, logger);
            Console.WriteLine($"Полный журнал сохранен в файл: {LogFileName}");
            return (int)ProgramCode.Ok;
        }
        catch (SettingsLoadException ex)
        {
            Console.WriteLine("Ошибка конфигурации: " + ex.Message);
            return (int)ProgramCode.ConfigError;
        }
        catch (IOException ex)
        {
            Console.WriteLine("Ошибка работы с файлом: " + ex.Message);
            return (int)ProgramCode.FileError;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Непредвиденная ошибка: " + ex.Message);
            return (int)ProgramCode.UnknownError;
        }
    }
}
