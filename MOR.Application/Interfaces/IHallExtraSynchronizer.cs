using MOR.Application.Models.Dtos;
using MOR.Domain.Entities;

namespace MOR.Application.Interfaces;

public interface IHallExtraSynchronizer
{
    public Task SynchronizeAsync(Hall hall, ICollection<ExtraPriceDto> requestedExtras);
}