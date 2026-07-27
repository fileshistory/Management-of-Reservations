namespace MOR.Domain.Entities;

/// <summary>
/// Represents the association between a hall and an extra service with a
/// hall-specific price.
///
/// This entity is used as a junction between <see cref="Hall"/> and
/// <see cref="Extra"/> and stores the price of the extra service for a
/// particular hall.
/// </summary>
public class HallExtraPrice
{
    public Guid Id { get; set; }
    
    /// <summary>
    /// Gets or sets the price of the extra service for this specific hall.
    /// </summary>
    public decimal Price { get; set; }
    
    public Guid HallId { get; set; }
    public Hall? Hall { get; set; }
    
    public Guid ExtraId { get; set; }
    public Extra? Extra { get; set; }
}