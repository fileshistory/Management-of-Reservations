namespace MOR.Domain.Entities;

/// <summary>
/// Represents an additional service that can be associated with a hall.
///
/// The entity is intentionally named <c>Extra</c> instead of <c>Service</c>
/// to avoid confusion with application service classes (for example,
/// <c>HallService</c>, <c>BookingService</c>, or <c>EmailService</c>).
/// 
/// In the user interface and API documentation, this entity should be
/// presented as a <b>Service</b>, since that terminology is required
/// for end users.
/// </summary>
public class Extra
{
    public Guid Id { get; set; }
    
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the collection of relationships between halls and extras.
    ///
    /// This is the many-to-many junction entity that associates halls with the
    /// extra and stores hall-specific pricing information.
    /// </summary>
    public ICollection<HallExtraPrice> HallsExtrasPrices { get; set; } = [];
}