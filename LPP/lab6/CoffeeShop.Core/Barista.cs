namespace CoffeeShop.Core;

public class Barista : IOrderHandler
{
    private readonly SimulationSettings _settings;
    private volatile bool _isBusy;

    public int Id { get; }
    public bool IsBusy => _isBusy;

    public event EventHandler<OrderEventArgs>? OrderStarted;
    public event EventHandler<OrderEventArgs>? OrderCompleted;

    public Barista(int id, SimulationSettings settings)
    {
        Id = id;
        _settings = settings;
    }

    public async Task ProcessAsync(Order order)
    {
        _isBusy = true;
        order.MarkInProgress(Id);
        OrderStarted?.Invoke(this, new OrderEventArgs(order));

        // Имитация приготовления кофе
        await Task.Delay(RandomDelay.Next(_settings.ProcessingTimeMs, _settings.ProcessingRandomMs));

        order.MarkCompleted();
        _isBusy = false;
        OrderCompleted?.Invoke(this, new OrderEventArgs(order));
    }
}
