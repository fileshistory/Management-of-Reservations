using Microsoft.EntityFrameworkCore;
using MOR.Application.Interfaces;
using MOR.Application.Interfaces.Data;
using MOR.Application.Models.Dtos;
using MOR.Application.Models.Exceptions;
using MOR.Domain.Entities;

namespace MOR.Application.Services;

public class HallExtraSynchronizer : IHallExtraSynchronizer
{
    private readonly IApplicationDbContext dbContext;

    public HallExtraSynchronizer(IApplicationDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task SynchronizeAsync(Hall hall, ICollection<ExtraPriceDto> requestedExtras)
    {
        requestedExtras ??= [];

        var requestedIds = requestedExtras
            .Select(x => x.Id)
            .ToHashSet();

        await EnsureExtrasExistAsync(requestedIds);
        await LoadHallExtrasAsync(hall);

        RemoveDeletedExtras(hall, requestedIds);
        AddOrUpdateExtras(hall, requestedExtras);
    }

    private async Task EnsureExtrasExistAsync(ICollection<Guid> requestedIds)
    {
        var existingIds = await dbContext.Extras
            .Where(x => requestedIds.Contains(x.Id))
            .Select(x => x.Id)
            .ToHashSetAsync();

        var missingIds = requestedIds.Except(existingIds).ToArray();

        if (missingIds.Length > 0)
        {
            throw new ResourceNotFoundException($"Services not found: {string.Join(", ", missingIds)}");
        }
    }

    private async Task LoadHallExtrasAsync(Hall hall)
    {
        await dbContext.Entry(hall)
            .Collection(h => h.HallsExtrasPrices)
            .LoadAsync();
    }

    private static void RemoveDeletedExtras(
        Hall hall,
        IReadOnlySet<Guid> requestedIds)
    {
        foreach (var relation in hall.HallsExtrasPrices.ToList())
        {
            if (!requestedIds.Contains(relation.ExtraId))
            {
                hall.HallsExtrasPrices.Remove(relation);
            }
        }
    }

    private static void AddOrUpdateExtras(Hall hall, ICollection<ExtraPriceDto> requestedExtras)
    {
        var currentRelations = hall.HallsExtrasPrices.ToDictionary(x => x.ExtraId);

        foreach (var request in requestedExtras)
        {
            if (currentRelations.TryGetValue(request.Id, out var relation))
            {
                relation.Price = request.Price;
                continue;
            }

            hall.HallsExtrasPrices.Add(new HallExtraPrice
            {
                ExtraId = request.Id,
                Price = request.Price
            });
        }
    }
}
