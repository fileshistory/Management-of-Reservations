using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MOR.Application.Filters.Halls.Interfaces;
using MOR.Application.Interfaces;
using MOR.Application.Interfaces.Data;
using MOR.Application.Models.Commands.Hall;
using MOR.Application.Models.Dtos;
using MOR.Application.Models.Exceptions;
using MOR.Application.Models.Queries;
using MOR.Domain.Entities;

namespace MOR.Application.Services;

public class HallService : IHallService
{
    private readonly IApplicationDbContext dbContext;
    private readonly IEnumerable<IHallFilter> hallFilters;

    public HallService(IApplicationDbContext dbContext, IEnumerable<IHallFilter> hallFilters)
    {
        this.dbContext = dbContext;
        this.hallFilters = hallFilters;
    }

    public async Task<Guid> CreateHallAsync(CreateHallCommand command)
    {
        var hall = new Hall
        {
            Name = command.Name,
            HourPrice = command.HourPrice,
            Capacity = command.Capacity,
        };
        
        dbContext.Halls.Add(hall);
        
        var extrasIds = command.Extras.Select(s => s.Id);
        
        var extras = await dbContext.Extras.Where(s => extrasIds.Contains(s.Id)).ToListAsync();
        
        foreach (var extraRequest in command.Extras)
        {
            var extra = extras.FirstOrDefault(s => s.Id == extraRequest.Id);

            if (extra == null)
            {
                throw new BadRequestException($"Service with id {extraRequest.Id} was not found");
            }
            
            hall.SetExtraPrice(extra.Id, extraRequest.Price);
        }

        await dbContext.SaveChangesAsync();
        
        return hall.Id;
    }

    public async Task UpdateHallAsync(UpdateHallCommand command)
    {
        var hall = await dbContext.Halls.FindAsync(command.Id);

        if (hall == null)
        {
            throw new BadRequestException($"Hall with id {command.Id} was not found");
        }

        if (command.Name != null)
        {
            hall.Name = command.Name;
        }

        if (command.Capacity != null)
        {
            hall.Capacity = (int)command.Capacity;
        }
        
        if (command.HourPrice != null)
        {
            hall.HourPrice = (decimal)command.HourPrice;
        }

        if (command.Extras != null)
        {
            var requestedExtraIds = command.Extras.Select(x => x.Id).ToHashSet();
            
            var existingExtraIds = await dbContext.Extras
                .Where(x => requestedExtraIds.Contains(x.Id))
                .Select(x => x.Id)
                .ToListAsync();

            var missingExtraIds = requestedExtraIds.Except(existingExtraIds).ToList();
            
            if (missingExtraIds.Count > 0)
            {
                throw new BadRequestException($"Services were not found: {string.Join(", ", missingExtraIds)}");
            }

            var currentExtraPrices = await dbContext.HallExtraPrices
                .Where(x => x.HallId == hall.Id)
                .ToListAsync();

            dbContext.HallExtraPrices.RemoveRange(
                currentExtraPrices.Where(x => !requestedExtraIds.Contains(x.ExtraId)));

            var pricesByExtraId = currentExtraPrices.ToDictionary(x => x.ExtraId);
            
            foreach (var extra in command.Extras)
            {
                if (pricesByExtraId.TryGetValue(extra.Id, out var currentExtraPrice))
                {
                    currentExtraPrice.Price = extra.Price;
                    continue;
                }

                dbContext.HallExtraPrices.Add(new HallExtraPrice
                {
                    HallId = hall.Id,
                    ExtraId = extra.Id,
                    Price = extra.Price,
                });
            }
        }
        
        dbContext.Halls.Update(hall);
        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteHallAsync(Guid id)
    {
        var hall = await dbContext.Halls.FindAsync(id);

        if (hall == null)
        {
            throw new BadRequestException($"Hall with id {id} was not found");
        }

        dbContext.Halls.Remove(hall);
        await dbContext.SaveChangesAsync();
    }

    public async Task<HallDto?> FindHallAsync(Guid id)
    {
        return await dbContext
            .Halls
            .AsNoTracking()
            .Where(h => h.Id == id)
            .Select(mapHallToHallDto)
            .FirstOrDefaultAsync();
    }
    
    public async Task<IEnumerable<HallDto>> GetHallsAsync(GetHallsQuery query)
    {
        var halls = dbContext.Halls.AsNoTracking();

        foreach (var filter in hallFilters)
        {
            filter.Apply(ref halls, query);
        }
        
        return await halls.Select(mapHallToHallDto).ToListAsync();
    }

    public async Task<IEnumerable<ExtraPriceDto>> GetHallExtrasAsync(Guid hallId)
    {
        return await dbContext
            .HallExtraPrices.Where(s => s.HallId == hallId)
            .Include(s => s.Extra)
            .Select(hsp => new ExtraPriceDto
            {
                Id = hsp.Extra.Id,
                Name = hsp.Extra.Name,
                Price = hsp.Price,
            })
            .ToListAsync();
    }

    private readonly Expression<Func<Hall, HallDto>> mapHallToHallDto = hall =>
        new HallDto
        {
            Id = hall.Id,
            Name = hall.Name,
            Capacity = hall.Capacity,
            HourPrice = hall.HourPrice,
            Extras = hall.HallsExtrasPrices.Select(hallExtraPrice => new ExtraPriceDto
            {
                Id = hallExtraPrice.Extra.Id,
                Name = hallExtraPrice.Extra.Name,
                Price = hallExtraPrice.Price,
            })
        };
}
