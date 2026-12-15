namespace CoffeeShop.Core;

public interface IOrderHandler
{
    int Id { get; }
    bool IsBusy { get; }

    event EventHandler<OrderEventArgs> OrderStarted;
    event EventHandler<OrderEventArgs> OrderCompleted;

    Task ProcessAsync(Order order);
}
