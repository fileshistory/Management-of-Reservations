using MOR.Domain.Entities;

namespace MOR.Tests.Filters.HallFilter;

public static class TestData
{
    public static class Extras
    {
        public static Guid Extra1 = Guid.NewGuid();
        public static Guid Extra2 = Guid.NewGuid();
        public static Guid Extra3 = Guid.NewGuid();
    }
    
    public static IEnumerable<Hall> Halls => new List<Hall>
    {
        new Hall
        {
            Name = "Hall 1",
            Capacity = 30,
            HourPrice = 1000,
            Bookings = [],
            HallsExtrasPrices = [
                new HallExtraPrice { ExtraId = Extras.Extra1 },
                new HallExtraPrice { ExtraId = Extras.Extra2 },
                new HallExtraPrice { ExtraId = Extras.Extra3 },
            ]
        },
        new Hall
        {
            Name = "Hall 2",
            Capacity = 50,
            HourPrice = 2500,
            Bookings = [],
            HallsExtrasPrices = [
                new HallExtraPrice { ExtraId = Extras.Extra2 },
                new HallExtraPrice { ExtraId = Extras.Extra3 },
            ]
        },
        new Hall
        {
            Name = "Hall 3",
            Capacity = 100,
            HourPrice = 2500,
            Bookings = [],
            HallsExtrasPrices = [
                new HallExtraPrice { ExtraId = Extras.Extra1 },
                new HallExtraPrice { ExtraId = Extras.Extra2 },
                new HallExtraPrice { ExtraId = Extras.Extra3 },
            ]
        },
        new Hall
        {
            Name = "Hall 4",
            Capacity = 200,
            HourPrice = 2500,
            Bookings = [],
            HallsExtrasPrices = [
                new HallExtraPrice { ExtraId = Extras.Extra1 },
                new HallExtraPrice { ExtraId = Extras.Extra2 },
                new HallExtraPrice { ExtraId = Extras.Extra3 },
            ]
        },
        new Hall
        {
            Name = "Hall 5",
            Capacity = 150,
            HourPrice = 2500,
            Bookings = [
                new BookingHall
                {
                    Date = new DateOnly(2026, 12, 12), StartTime = new TimeOnly(8, 00), EndTime = new TimeOnly(16, 00)
                },
                new BookingHall
                {
                    Date = new DateOnly(2026, 12, 12), StartTime = new TimeOnly(18, 00), EndTime = new TimeOnly(23, 00)
                }
            ],
            HallsExtrasPrices = [
                new HallExtraPrice { ExtraId = Extras.Extra2 },
                new HallExtraPrice { ExtraId = Extras.Extra3 },
            ]
        },
        new Hall
        {
            Name = "Hall 6",
            Capacity = 150,
            HourPrice = 2500,
            Bookings = [],
            HallsExtrasPrices = [
                new HallExtraPrice { ExtraId = Extras.Extra1 },
                new HallExtraPrice { ExtraId = Extras.Extra3 },
            ]
        },
        new Hall
        {
            Name = "Hall 7",
            Capacity = 250,
            HourPrice = 2500,
            Bookings = [],
            HallsExtrasPrices = [
                new HallExtraPrice { ExtraId = Extras.Extra1 },
                new HallExtraPrice { ExtraId = Extras.Extra2 },
                new HallExtraPrice { ExtraId = Extras.Extra3 },
            ]
        },
        new Hall
        {
            Name = "Hall 8",
            Capacity = 200,
            HourPrice = 2500,
            Bookings = [
                new BookingHall
                {
                    Date = new DateOnly(2026, 12, 13), StartTime = new TimeOnly(18, 00), EndTime = new TimeOnly(23, 00)
                }
            ],
            HallsExtrasPrices = [
                new HallExtraPrice { ExtraId = Extras.Extra1 },
                new HallExtraPrice { ExtraId = Extras.Extra2 },
                new HallExtraPrice { ExtraId = Extras.Extra3 },
            ]
        },
        new Hall
        {
            Name = "Hall 9",
            Capacity = 60,
            HourPrice = 2500,
            Bookings = [],
            HallsExtrasPrices = [
                new HallExtraPrice { ExtraId = Extras.Extra1 },
                new HallExtraPrice { ExtraId = Extras.Extra2 },
                new HallExtraPrice { ExtraId = Extras.Extra3 },
            ]
        },
        new Hall
        {
            Name = "Hall 10",
            Capacity = 80,
            HourPrice = 2500,
            Bookings = [
                new BookingHall
                {
                    Date = new DateOnly(2026, 12, 12), StartTime = new TimeOnly(18, 00), EndTime = new TimeOnly(23, 00)
                }
            ],
            HallsExtrasPrices = [
                new HallExtraPrice { ExtraId = Extras.Extra1 },
                new HallExtraPrice { ExtraId = Extras.Extra2 },
            ]
        },
    };
}