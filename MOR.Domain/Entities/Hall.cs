namespace MOR.Domain.Entities;

public class Hall
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public int Capacity { get; set; }
    public decimal HourPrice { get; set; }

    public ICollection<HallExtraPrice> HallsExtrasPrices { get; set; } = [];
    
    public ICollection<BookingHall> Bookings { get; set; } = [];
}

