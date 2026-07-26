namespace MOR.Domain.Entities;

public class RateRule
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public decimal Multiplier { get; set; }
}