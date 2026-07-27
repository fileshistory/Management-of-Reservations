using Mapster;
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

    public async Task<Guid> Create(CreateExtraCommand command, CancellationToken cancellationToken)
    {
        var extra = new Extra
        {
            Name = command.Name,
        };
        
        dbContext.Extras.Add(extra);
        await dbContext.SaveChangesAsync(cancellationToken);
        
        return extra.Id;
    }

    public async Task Update(UpdateExtraCommand command, CancellationToken cancellationToken)
    {
        var extra = await dbContext.Extras.FirstOrDefaultAsync(e => e.Id == command.Id, cancellationToken);

        if (extra == null)
        {
            throw new ResourceNotFoundException("Service not found");
        }

        if (!string.IsNullOrEmpty(command.Name))
        {
            extra.Name = command.Name;
        }
        
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task Delete(Guid id, CancellationToken cancellationToken)
    {
        var extra = await dbContext.Extras.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        if (extra == null)
        {
            throw new ResourceNotFoundException("Service not found");
        }
        
        dbContext.Extras.Remove(extra);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<ICollection<ExtraDto>> GetExtrasAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Extras.ProjectToType<ExtraDto>().ToListAsync(cancellationToken);
    }
}