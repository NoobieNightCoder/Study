namespace CoffeeShop.Core;

public enum OrderStatus
{
    Created,    // заказ создан
    InQueue,    // ждет свободного бариста
    InProgress, // бариста готовит кофе
    Completed   // заказ выполнен
}
