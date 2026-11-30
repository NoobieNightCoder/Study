using System;

namespace Program
{
    public static class Program
    {
        public static void Main()
        {
            var printer = new ConsolePrinter();
            var runner = new ProgramRunner(printer);

            try
            {
                runner.Run();
            }
            catch (Exception ex)
            {
                printer.PrintError($"Непредвиденная ошибка: {ex.Message}");
            }
        }
    }
}