namespace MOR.Domain.Entities;

public class Extra
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    
    public ICollection<HallExtraPrice> HallsExtrasPrices { get; set; } = [];
}