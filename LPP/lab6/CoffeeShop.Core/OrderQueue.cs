namespace CoffeeShop.Core;

public class OrderQueue
{
    private readonly Queue<Order> _orders = new();
    private readonly object _lock = new();
    private int _maxLength;

    public int Count
    {
        get { lock (_lock) { return _orders.Count; } }
    }

    public int MaxLength
    {
        get { lock (_lock) { return _maxLength; } }
    }

    public void Enqueue(Order order)
    {
        lock (_lock)
        {
            _orders.Enqueue(order);
            if (_orders.Count > _maxLength) _maxLength = _orders.Count;
        }
    }

    public bool TryDequeue(out Order? order)
    {
        lock (_lock)
        {
            return _orders.TryDequeue(out order);
        }
    }
}
