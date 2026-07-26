namespace MOR.Domain.Entities;

public class BookingExtra
{
    public Guid Id { get; set; }
    
    public Guid BookingHallId { get; set; }
    public BookingHall? BookingHall { get; set; }
    
    public Guid HallExtraPriceId { get; set; }
    public HallExtraPrice? HallExtraPrice { get; set; }
}