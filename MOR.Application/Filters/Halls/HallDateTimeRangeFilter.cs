using MOR.Application.Filters.Halls.Interfaces;
using MOR.Application.Models.Queries;
using MOR.Domain.Entities;

namespace MOR.Application.Filters.Halls;

public sealed class HallDateTimeRangeFilter : IHallFilter
{
    public void Apply(ref IQueryable<Hall> query, GetHallsQuery request)
    {
        if (request.Date is null || request.StartTime is null || request.EndTime is null)
        {
            return;
        }

        var start = request.StartTime.Value;
        var end = request.EndTime.Value;

        query = query.Where(hall => 
            !hall.Bookings.Any(booking => 
                booking.StartTime < end && booking.EndTime > start && booking.Date == request.Date
            )
        );
    }
}