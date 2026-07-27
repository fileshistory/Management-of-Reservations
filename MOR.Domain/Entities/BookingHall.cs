namespace MOR.Domain.Entities;

/// <summary>
/// Represents a reservation of a hall made by a user.
///
/// A booking reserves a specific hall for a particular date and time interval
/// and records the total cost of the reservation.
/// </summary>
public class BookingHall
{
    public Guid Id { get; set; }
    
    public DateOnly Date { get; set; }
    
    public TimeOnly StartTime  { get; set; }
    public TimeOnly EndTime { get; set; }

    /// <summary>
    /// Gets or sets the total price of the reservation at the time of booking.
    ///
    /// The value is stored to preserve the original reservation cost and ensure
    /// that future changes to hall or extra prices do not affect existing bookings.
    /// </summary>
    public decimal TotalPrice { get; set; }
    
    /// <summary>
    /// Gets or sets the identifier of the user who made the reservation.
    /// </summary>
    public Guid UserId { get; set; }
    
    public Guid HallId { get; set; }
    public Hall? Hall { get; set; }

    /// <summary>
    /// Gets or sets the collection of junction entities linking this booking
    /// to the selected extras.
    ///
    /// Each relationship represents an extra associated with this booking.
    /// </summary>
    public ICollection<BookingExtra> BookingExtras { get; set; } = [];
}
