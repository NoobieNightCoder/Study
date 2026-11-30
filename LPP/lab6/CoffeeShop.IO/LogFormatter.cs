namespace CoffeeShop.IO;

internal static class LogFormatter
{
    public static string Format(string message)
    {
        return $"{DateTime.Now:HH:mm:ss} - {message}";
    }
}
