using System.Text.Json;
using CoffeeShop.Core;

namespace CoffeeShop.IO;

public class SettingsLoader
{
    public SimulationSettings Load(string path)
    {
        if (!File.Exists(path))
            throw new SettingsLoadException($"Файл конфигурации не найден: {path}");

        try
        {
            string json = File.ReadAllText(path);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var settings = JsonSerializer.Deserialize<SimulationSettings>(json, options);

            if (settings == null)
                throw new SettingsLoadException("Файл конфигурации пуст.");

            return settings;
        }
        catch (JsonException ex)
        {
            throw new SettingsLoadException($"Файл конфигурации содержит некорректные данные: {ex.Message}", ex);
        }
        catch (IOException ex)
        {
            throw new SettingsLoadException($"Не удалось прочитать файл конфигурации: {ex.Message}", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new SettingsLoadException($"Нет доступа к файлу конфигурации: {ex.Message}", ex);
        }
    }
}
