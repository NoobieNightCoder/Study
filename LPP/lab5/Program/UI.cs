using System;

namespace Program
{
    public class ConsolePrinter
    {
        public void PrintHeader(string title)
        {
            Console.WriteLine();
            Console.WriteLine($"=== {title} ===");
        }

        public void PrintResult(string description, object result)
        {
            Console.WriteLine($"{description} = {result}");
        }

        public void PrintError(string message)
        {
            Console.WriteLine($"Ошибка: {message}");
        }
    }
}