using MOR.Application.Models.Commands.Extra;
using MOR.Application.Models.Dtos;

namespace MOR.Application.Interfaces;

public interface IExtraService
{
    Task<Guid> Create(CreateExtraCommand command);
    Task Update(UpdateExtraCommand command);
    Task Delete(Guid id);
    Task<ICollection<ExtraDto>> GetExtrasAsync();
}