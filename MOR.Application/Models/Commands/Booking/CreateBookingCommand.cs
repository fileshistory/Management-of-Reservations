namespace MOR.Application.Models.Commands.Booking;

public record CreateBookingCommand
{
    public Guid HallId { get; set; }
    
    public DateOnly Date { get; set; }
    
    public TimeOnly StartTime { get; set; }
    
    public TimeOnly EndTime { get; set; }
    
    public ICollection<Guid> ServicesIds { get; set; } = [];
}