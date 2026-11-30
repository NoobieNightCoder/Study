namespace CoffeeShop.Core;

public class EventReporter
{
    private readonly IEventLogger _logger;

    public EventReporter(IEventLogger logger)
    {
        _logger = logger;
    }

    public void Subscribe(OrderGenerator generator)
    {
        generator.OrderCreated += (s, e) => _logger.Log($"Генератор: клиент {e.Order.Id} сделал заказ #{e.Order.Id}");
    }

    public void Subscribe(IOrderHandler handler)
    {
        handler.OrderStarted += (s, e) => _logger.Log($"Бариста {handler.Id} начал готовить заказ #{e.Order.Id}");

        handler.OrderCompleted += (s, e) => _logger.Log($"Бариста {handler.Id} приготовил заказ #{e.Order.Id}. Клиент {e.Order.Id} получил кофе (ждал {e.Order.TotalTime.TotalSeconds:F2} с)");
    }

    public void Subscribe(OrderManager manager)
    {
        manager.QueueChanged += (s, e) =>
        {
            string action = e.IsAdded ? "ждёт в очереди" : "взят из очереди";
            _logger.Log($"Заказ #{e.Order.Id} {action}. Длина очереди: {e.Length}");
        };
    }
}
