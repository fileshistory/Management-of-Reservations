using MOR.Application.Filters.Halls.Interfaces;
using MOR.Application.Models.Queries;
using MOR.Domain.Entities;

namespace MOR.Application.Filters.Halls;

public sealed class HallExtrasFilter : IHallFilter
{
    public void Apply(ref IQueryable<Hall> query, GetHallsQuery request)
    {
        if (request.Services.Any())
        {
            query = query.Where(h => 
                h.HallsExtrasPrices.Any(hallExtraPrice => request.Services.Contains(hallExtraPrice.ExtraId))
            );
        }
    }
}