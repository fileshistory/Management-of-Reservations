using Microsoft.EntityFrameworkCore;
using MOR.Application.Interfaces;
using MOR.Application.Interfaces.Data;
using MOR.Application.Models.Commands.Extra;
using MOR.Application.Models.Dtos;
using MOR.Application.Models.Exceptions;
using MOR.Domain.Entities;

namespace MOR.Application.Services;

public class ExtraService : IExtraService
{
    private readonly IApplicationDbContext dbContext;

    public ExtraService(IApplicationDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<Guid> Create(CreateExtraCommand command)
    {
        var extra = new Extra
        {
            Name = command.Name,
        };
        
        dbContext.Extras.Add(extra);
        await dbContext.SaveChangesAsync();
        
        return extra.Id;
    }

    public async Task Update(UpdateExtraCommand command)
    {
        var extra = await dbContext.Extras.FindAsync(command.Id);

        if (extra == null)
        {
            throw new BadRequestException("Service not found");
        }

        if (!string.IsNullOrEmpty(command.Name))
        {
            extra.Name = command.Name;
        }
        
        await dbContext.SaveChangesAsync();
    }

    public async Task Delete(Guid id)
    {
        var extra = await dbContext.Extras.FindAsync(id);

        if (extra == null)
        {
            throw new BadRequestException("Service not found");
        }
        
        dbContext.Extras.Remove(extra);
        await dbContext.SaveChangesAsync();
    }

    public async Task<ICollection<ExtraDto>> GetExtrasAsync()
    {
        return await dbContext.Extras.Select(extra => new ExtraDto
        {
            Id = extra.Id,
            Name = extra.Name,
        }).ToListAsync();
    }
}