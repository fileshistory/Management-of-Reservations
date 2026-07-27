using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using MOR.Domain.Entities;

namespace MOR.Application.Interfaces.Data;

public interface IApplicationDbContext
{
    DbSet<Hall> Halls { get; }
    DbSet<Extra> Extras { get; }
    DbSet<HallExtraPrice> HallExtraPrices { get; }
    DbSet<BookingHall> BookingHalls { get; }
    DbSet<BookingExtra> BookingExtras { get; }
    DbSet<RateRule> RateRules { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    EntityEntry<TEntity> Entry<TEntity>(TEntity entity) where TEntity : class;
}