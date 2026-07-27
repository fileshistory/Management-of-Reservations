namespace MOR.Domain.Entities;

/// <summary>
/// Represents a hall available for reservation.
///
/// A hall contains the information required to identify it and determine
/// its rental conditions.
/// </summary>
public class Hall
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public int Capacity { get; set; }
    public decimal HourPrice { get; set; }

    /// <summary>
    /// Gets or sets the collection of junction entities linking this hall to
    /// available extras.
    ///
    /// Each relationship stores additional metadata, such as the price of a
    /// particular extra for this hall.
    /// </summary>
    public ICollection<HallExtraPrice> HallsExtrasPrices { get; set; } = [];
    
    /// <summary>
    /// Gets or sets the collection of booking relationships associated with this hall.
    ///
    /// Each relationship represents a reservation of the hall for a specific
    /// date and time interval.
    /// </summary>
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
    
    public void Update(string? name, int? capacity, decimal? hourPrice)
    {
        if (name is not null)
            Name = name;

        if (capacity.HasValue)
            Capacity = capacity.Value;

        if (hourPrice.HasValue)
            HourPrice = hourPrice.Value;
    }
}

