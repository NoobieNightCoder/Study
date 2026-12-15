namespace CoffeeShop.IO;

public static class ConsoleInput
{
    public static int ReadBaristaCount(int min, int max)
    {
        while (true)
        {
            Console.Write($"Введите количество бариста ({min}-{max}): ");
            string? line = Console.ReadLine();

            if (line == null)
                throw new InvalidOperationException("Ввод прерван.");

            if (int.TryParse(line, out int count) && count >= min && count <= max)
                return count;

            Console.WriteLine($"Ошибка: нужно ввести целое число от {min} до {max}.");
        }
    }
}
