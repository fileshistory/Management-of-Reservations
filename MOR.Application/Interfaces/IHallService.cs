using MOR.Application.Models.Commands.Hall;
using MOR.Application.Models.Dtos;
using MOR.Application.Models.Queries;

namespace MOR.Application.Interfaces;

public interface IHallService
{
    Task<Guid> CreateHallAsync(CreateHallCommand command);

    Task UpdateHallAsync(UpdateHallCommand command);

    Task DeleteHallAsync(Guid id);

    Task<HallDto?> FindHallAsync(Guid id);

    Task<IEnumerable<HallDto>> GetHallsAsync(GetHallsQuery query);

    Task<IEnumerable<ExtraPriceDto>> GetHallExtrasAsync(Guid hallId);
}