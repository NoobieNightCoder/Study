namespace CoffeeShop.IO;

public class SettingsLoadException : Exception
{
    public SettingsLoadException(string message) : base(message) { }

    public SettingsLoadException(string message, Exception inner) : base(message, inner) { }
}
