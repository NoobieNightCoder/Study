namespace CoffeeShop.Core;

public class Cafe
{
    public const int MinBaristaCount = 1;
    public const int MaxBaristaCount = 3;

    private readonly SimulationSettings _settings;
    private readonly int _baristaCount;
    private readonly IEventLogger _logger;

    public Cafe(SimulationSettings settings, int baristaCount, IEventLogger logger)
    {
        if (baristaCount < MinBaristaCount || baristaCount > MaxBaristaCount)
            throw new ArgumentOutOfRangeException(nameof(baristaCount),
                $"Количество бариста должно быть от {MinBaristaCount} до {MaxBaristaCount}.");

        _settings = settings;
        _baristaCount = baristaCount;
        _logger = logger;
    }

    public async Task<Statistics> RunAsync()
    {
        var generator = new OrderGenerator(_settings);
        var baristas = Enumerable.Range(1, _baristaCount)
                                 .Select(id => new Barista(id, _settings))
                                 .ToList();

        // Подписчик журнала создаётся раньше менеджера,
        // чтобы сообщение о заказе появлялось раньше сообщений об очереди.
        var reporter = new EventReporter(_logger);
        reporter.Subscribe(generator);
        foreach (var barista in baristas)
            reporter.Subscribe(barista);

        var manager = new OrderManager(generator, baristas, _settings.OrderCount);
        reporter.Subscribe(manager);

        _logger.Log($"Кофейня открыта. Бариста: {_baristaCount}, заказов: {_settings.OrderCount}");

        await generator.RunAsync();
        await manager.WaitUntilAllCompletedAsync();

        _logger.Log("Все заказы выполнены. Кофейня закрыта.");
        return manager.GetStatistics();
    }
}
