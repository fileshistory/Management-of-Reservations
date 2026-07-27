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
    private readonly IHallExtraSynchronizer hallExtraSynchronizer;

    public HallService(
        IApplicationDbContext dbContext,
        IEnumerable<IHallFilter> hallFilters,
        IHallExtraSynchronizer hallExtraSynchronizer)
    {
        this.dbContext = dbContext;
        this.hallFilters = hallFilters;
        this.hallExtraSynchronizer = hallExtraSynchronizer;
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
        
        await hallExtraSynchronizer.SynchronizeAsync(hall, command.Extras);
        await dbContext.SaveChangesAsync();
        
        return hall.Id;
    }

    public async Task UpdateHallAsync(UpdateHallCommand command)
    {
        var hall = await dbContext.Halls.FindAsync(command.Id);

        if (hall == null)
        {
            throw new ResourceNotFoundException($"Hall with id {command.Id} was not found");
        }
        
        hall.Update(command.Name, command.Capacity, command.HourPrice);

        if (command.Extras != null)
        {
            await hallExtraSynchronizer.SynchronizeAsync(hall, command.Extras);
        }
        
        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteHallAsync(Guid id)
    {
        var hall = await dbContext.Halls.FindAsync(id);

        if (hall == null)
        {
            throw new ResourceNotFoundException($"Hall with id {id} was not found");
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
