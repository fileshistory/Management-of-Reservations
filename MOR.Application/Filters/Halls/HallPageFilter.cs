using MOR.Application.Filters.Halls.Interfaces;
using MOR.Application.Models.Queries;
using MOR.Domain.Entities;

namespace MOR.Application.Filters.Halls;

public sealed class HallPageFilter : IHallFilter
{
    public void Apply(ref IQueryable<Hall> query, GetHallsQuery request)
    {
        int offset = CalculateOffset(request.Page, request.PerPage);
        query = query.Skip(offset).Take(request.PerPage);
    }
    
    private int CalculateOffset(int page, int perPage) => page <= 1 ? 0 : page * perPage - perPage;
}