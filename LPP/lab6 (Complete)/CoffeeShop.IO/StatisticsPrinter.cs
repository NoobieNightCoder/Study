using CoffeeShop.Core;

namespace CoffeeShop.IO;

public static class StatisticsPrinter
{
    public static void Print(Statistics statistics, IEventLogger logger)
    {
        logger.Log("----- Итоговая статистика -----");
        logger.Log($"Создано заявок: {statistics.CreatedCount}");
        logger.Log($"Обработано заявок: {statistics.ProcessedCount}");
        logger.Log($"Общее время выполнения заявок: {statistics.TotalTime.TotalSeconds:F2} с");
        logger.Log($"Среднее время выполнения заявки: {statistics.AverageTime.TotalSeconds:F2} с");
        logger.Log($"Максимальная длина очереди: {statistics.MaxQueueLength}");
    }
}
