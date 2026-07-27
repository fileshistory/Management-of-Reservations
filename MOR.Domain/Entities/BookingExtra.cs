namespace MOR.Domain.Entities;

/// <summary>
/// Represents an additional service included in a hall reservation.
///
/// Each instance indicates that a specific extra service was selected for
/// a particular booking.
/// </summary>
public class BookingExtra
{
    public Guid Id { get; set; }
    
    public Guid BookingHallId { get; set; }
    public BookingHall? BookingHall { get; set; }
    
    public Guid HallExtraPriceId { get; set; }
    public HallExtraPrice? HallExtraPrice { get; set; }
}