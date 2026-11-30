namespace CoffeeShop.Core;

public class Order
{
    public int Id { get; }
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? CompletedAt { get; private set; }
    public int? HandlerId { get; private set; }

    public TimeSpan TotalTime =>
        CompletedAt.HasValue ? CompletedAt.Value - CreatedAt : TimeSpan.Zero;

    public Order(int id)
    {
        Id = id;
        Status = OrderStatus.Created;
        CreatedAt = DateTime.Now;
    }

    public void MarkInQueue()
    {
        Status = OrderStatus.InQueue;
    }

    public void MarkInProgress(int handlerId)
    {
        HandlerId = handlerId;
        Status = OrderStatus.InProgress;
    }

    public void MarkCompleted()
    {
        Status = OrderStatus.Completed;
        CompletedAt = DateTime.Now;
    }
}
