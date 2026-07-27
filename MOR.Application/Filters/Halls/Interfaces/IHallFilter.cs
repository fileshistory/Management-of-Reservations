using MOR.Application.Models.Queries;
using MOR.Domain.Entities;

namespace MOR.Application.Filters.Halls.Interfaces;

public interface IHallFilter
{
    void Apply(ref IQueryable<Hall> query, GetHallsQuery request);
}