namespace CoffeeShop.Core;

public class OrderGenerator
{
    private readonly SimulationSettings _settings;

    public event EventHandler<OrderEventArgs>? OrderCreated;

    public OrderGenerator(SimulationSettings settings)
    {
        _settings = settings;
    }

    public async Task RunAsync()
    {
        for (int id = 1; id <= _settings.OrderCount; id++)
        {
            await Task.Delay(RandomDelay.Next(_settings.GenerationIntervalMs, _settings.GenerationRandomMs));

            var order = new Order(id);
            OrderCreated?.Invoke(this, new OrderEventArgs(order));
        }
    }
}
