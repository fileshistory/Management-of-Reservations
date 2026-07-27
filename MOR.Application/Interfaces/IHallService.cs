using MOR.Application.Models.Commands.Hall;
using MOR.Application.Models.Dtos;
using MOR.Application.Models.Queries;

namespace MOR.Application.Interfaces;

public interface IHallService
{
    Task<Guid> CreateHallAsync(CreateHallCommand command, CancellationToken cancellationToken);

    Task UpdateHallAsync(UpdateHallCommand command, CancellationToken cancellationToken);

    Task DeleteHallAsync(Guid id, CancellationToken cancellationToken);

    Task<HallDto?> FindHallAsync(Guid id, CancellationToken cancellationToken);

    Task<IEnumerable<HallDto>> GetHallsAsync(GetHallsQuery query, CancellationToken cancellationToken);

    Task<IEnumerable<ExtraPriceDto>> GetHallExtrasAsync(Guid hallId, CancellationToken cancellationToken);
}