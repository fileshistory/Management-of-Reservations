using MOR.Application.Models.Commands.Extra;
using MOR.Application.Models.Dtos;

namespace MOR.Application.Interfaces;

public interface IExtraService
{
    Task<Guid> Create(CreateExtraCommand command, CancellationToken cancellationToken);
    Task Update(UpdateExtraCommand command, CancellationToken cancellationToken);
    Task Delete(Guid id, CancellationToken cancellationToken);
    Task<ICollection<ExtraDto>> GetExtrasAsync(CancellationToken cancellationToken);
}