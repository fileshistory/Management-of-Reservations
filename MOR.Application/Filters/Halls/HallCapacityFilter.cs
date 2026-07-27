using MOR.Application.Filters.Halls.Interfaces;
using MOR.Application.Models.Queries;
using MOR.Domain.Entities;

namespace MOR.Application.Filters.Halls;

public sealed class HallCapacityFilter : IHallFilter
{
    public void Apply(ref IQueryable<Hall> query, GetHallsQuery request)
    {
        if (request.Capacity is not null)
        {
            query = query.Where(x => x.Capacity >= request.Capacity);
        }
    }
}