namespace CoffeeShop.Core;

public class OrderEventArgs : EventArgs
{
    public Order Order { get; }

    public OrderEventArgs(Order order)
    {
        Order = order;
    }
}

public class QueueChangedEventArgs : EventArgs
{
    public Order Order { get; }
    public bool IsAdded { get; }   // true - заявка добавлена  false - заявка взята из очереди
    public int Length { get; }

    public QueueChangedEventArgs(Order order, bool isAdded, int length)
    {
        Order = order;
        IsAdded = isAdded;
        Length = length;
    }
}
