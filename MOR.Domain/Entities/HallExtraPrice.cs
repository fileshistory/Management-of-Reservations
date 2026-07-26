namespace MOR.Domain.Entities;

public class HallExtraPrice
{
    public Guid Id { get; set; }
    public decimal Price { get; set; }
    
    public Guid HallId { get; set; }
    public Hall? Hall { get; set; }
    
    public Guid ExtraId { get; set; }
    public Extra? Extra { get; set; }
}