namespace MOR.Domain.Entities;

public class BookingHall
{
    public Guid Id { get; set; }
    
    public DateOnly Date { get; set; }
    
    public TimeOnly StartTime  { get; set; }
    public TimeOnly EndTime { get; set; }

    public decimal TotalPrice { get; set; }
    
    public Guid UserId { get; set; }
    
    public Guid HallId { get; set; }
    public Hall? Hall { get; set; }

    public ICollection<BookingExtra> BookingExtras { get; set; } = [];
}
