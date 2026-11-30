namespace CoffeeShop.Core;

public class Statistics
{
    public int CreatedCount { get; }
    public int ProcessedCount { get; }
    public TimeSpan TotalTime { get; }
    public TimeSpan AverageTime { get; }
    public int MaxQueueLength { get; }

    public Statistics(IEnumerable<Order> orders, int maxQueueLength)
    {
        var allOrders = orders.ToList();
        var completed = allOrders.Where(o => o.Status == OrderStatus.Completed).ToList();

        CreatedCount = allOrders.Count;
        ProcessedCount = completed.Count;
        TotalTime = TimeSpan.FromTicks(completed.Sum(o => o.TotalTime.Ticks));
        AverageTime = ProcessedCount > 0 ? TotalTime / ProcessedCount : TimeSpan.Zero;
        MaxQueueLength = maxQueueLength;
    }
}
