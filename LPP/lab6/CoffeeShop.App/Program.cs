using System.Text;
using CoffeeShop.Core;
using CoffeeShop.IO;

namespace CoffeeShop.App;

public static class Program
{
    private const string LogFileName = "coffeeshop_log.txt";

    public static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        try
        {
            string configPath = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "config.json");

            var settings = new SettingsLoader().Load(configPath);

            var errors = settings.Validate();
            if (errors.Count > 0)
            {
                Console.WriteLine("Ошибки в конфигурации:");
                errors.ForEach(error => Console.WriteLine("  - " + error));
                return 1;
            }

            int baristaCount = ConsoleInput.ReadBaristaCount(Cafe.MinBaristaCount, Cafe.MaxBaristaCount);

            using var fileLogger = new FileEventLogger(LogFileName);
            var logger = new CompositeEventLogger(new ConsoleEventLogger(), fileLogger);

            var shop = new Cafe(settings, baristaCount, logger);
            var statistics = await shop.RunAsync();

            StatisticsPrinter.Print(statistics, logger);
            Console.WriteLine($"Полный журнал сохранён в файл: {LogFileName}");
            return 0;
        }
        catch (SettingsLoadException ex)
        {
            Console.WriteLine("Ошибка конфигурации: " + ex.Message);
            return 1;
        }
        catch (IOException ex)
        {
            Console.WriteLine("Ошибка работы с файлом: " + ex.Message);
            return 2;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Непредвиденная ошибка: " + ex.Message);
            return 3;
        }
    }
}
