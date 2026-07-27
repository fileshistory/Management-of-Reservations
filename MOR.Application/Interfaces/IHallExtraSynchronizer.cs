using MOR.Application.Models.Dtos;
using MOR.Domain.Entities;

namespace MOR.Application.Interfaces;

/// <summary>
/// Defines a service responsible for synchronizing hall and extra services.
///
/// The synchronizer updates the hall's extra service assignments according to
/// the requested collection: existing extras can be updated, removed, or new
/// extras can be added.
/// </summary>
public interface IHallExtraSynchronizer
{
    public Task SynchronizeAsync(Hall hall, ICollection<ExtraPriceDto> requestedExtras, CancellationToken cancellationToken);
}