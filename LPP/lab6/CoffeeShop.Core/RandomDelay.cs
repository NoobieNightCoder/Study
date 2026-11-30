namespace CoffeeShop.Core;

public static class RandomDelay
{
    public static TimeSpan Next(int baseMs, int randomMs)
    {
        int extra = Random.Shared.Next(0, randomMs + 1);
        return TimeSpan.FromMilliseconds(baseMs + extra);
    }
}
