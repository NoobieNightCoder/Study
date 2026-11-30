namespace CoffeeShop.Core;

public class OrderManager
{
    private readonly object _lock = new();
    private readonly OrderQueue _queue = new();
    private readonly List<IOrderHandler> _handlers;
    private readonly List<Order> _allOrders = new();
    private readonly int _expectedCount;
    private readonly TaskCompletionSource _allCompleted =
        new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int _completedCount;

    public event EventHandler<QueueChangedEventArgs>? QueueChanged;

    public OrderManager(OrderGenerator generator, IEnumerable<IOrderHandler> handlers, int expectedCount)
    {
        _handlers = handlers.ToList();
        _expectedCount = expectedCount;

        generator.OrderCreated += OnOrderCreated;
        foreach (var handler in _handlers)
            handler.OrderCompleted += OnOrderCompleted;
    }

    public Task WaitUntilAllCompletedAsync() => _allCompleted.Task;

    public Statistics GetStatistics()
    {
        lock (_lock)
        {
            return new Statistics(_allOrders, _queue.MaxLength);
        }
    }

    private void OnOrderCreated(object? sender, OrderEventArgs e)
    {
        lock (_lock)
        {
            _allOrders.Add(e.Order);

            var freeHandler = FindFreeHandler();
            if (freeHandler != null && _queue.Count == 0)
            {
                StartProcessing(freeHandler, e.Order);
            }
            else
            {
                e.Order.MarkInQueue();
                _queue.Enqueue(e.Order);
                QueueChanged?.Invoke(this, new QueueChangedEventArgs(e.Order, true, _queue.Count));
            }
        }
    }

    private void OnOrderCompleted(object? sender, OrderEventArgs e)
    {
        lock (_lock)
        {
            _completedCount++;
            GiveQueuedOrdersToFreeHandlers();

            if (_completedCount == _expectedCount)
                _allCompleted.TrySetResult();
        }
    }

    private void GiveQueuedOrdersToFreeHandlers()
    {
        while (true)
        {
            var handler = FindFreeHandler();
            if (handler == null || !_queue.TryDequeue(out var order))
                return;

            QueueChanged?.Invoke(this, new QueueChangedEventArgs(order!, false, _queue.Count));
            StartProcessing(handler, order!);
        }
    }

    private IOrderHandler? FindFreeHandler()
    {
        return _handlers.FirstOrDefault(h => !h.IsBusy);
    }

    private static void StartProcessing(IOrderHandler handler, Order order)
    {
        _ = handler.ProcessAsync(order);
    }
}
