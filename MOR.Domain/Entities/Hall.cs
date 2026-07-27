namespace MOR.Domain.Entities;

public class Hall
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public int Capacity { get; set; }
    public decimal HourPrice { get; set; }

    public ICollection<HallExtraPrice> HallsExtrasPrices { get; set; } = [];
    
    public ICollection<BookingHall> Bookings { get; set; } = [];
    
    public void SetExtraPrice(Guid extraId, decimal price)
    {
        var extra = HallsExtrasPrices.FirstOrDefault(x => x.ExtraId == extraId);

        if (extra == null)
        {
            HallsExtrasPrices.Add(new HallExtraPrice
            {
                ExtraId = extraId,
                Price = price
            });

            return;
        }

        extra.Price = price;
    }
    
    public void RemoveExtra(Guid extraId)
    {
        var extra = HallsExtrasPrices.FirstOrDefault(x => x.ExtraId == extraId);

        if (extra != null)
        {
            HallsExtrasPrices.Remove(extra);
        }
    }
}

