namespace CoffeeShop.Core;

public class SimulationSettings
{
    public int OrderCount { get; set; } = 10;

    // Базовый интервал между заказами (n) в мс
    public int GenerationIntervalMs { get; set; } = 500;

    // Максимальная случайная добавка к интервалу в мс
    public int GenerationRandomMs { get; set; } = 300;

    // Базовое время приготовления (m) в мс
    public int ProcessingTimeMs { get; set; } = 1500;

    // Максимальная случайная добавка ко времени приготовления в мс
    public int ProcessingRandomMs { get; set; } = 700;

    public List<string> Validate()
    {
        var errors = new List<string>();

        if (OrderCount < 10)
            errors.Add("OrderCount: должно быть не меньше 10.");
        if (GenerationIntervalMs <= 0)
            errors.Add("GenerationIntervalMs: должно быть больше 0.");
        if (GenerationRandomMs < 0)
            errors.Add("GenerationRandomMs: не может быть отрицательным.");
        if (ProcessingTimeMs <= 0)
            errors.Add("ProcessingTimeMs: должно быть больше 0.");
        if (ProcessingRandomMs < 0)
            errors.Add("ProcessingRandomMs: не может быть отрицательным.");

        return errors;
    }
}
