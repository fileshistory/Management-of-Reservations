using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MOR.Application.Interfaces.Data;
using MOR.Domain.Entities;
using MOR.Infrastructure.Identity.Models;

namespace MOR.Infrastructure.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>(options), IApplicationDbContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<HallExtraPrice>(entity =>
        {
            entity.HasKey(hs => hs.Id);
            
            entity.HasIndex(x => new { x.HallId, x.ExtraId }).IsUnique();

            entity.HasOne(hsp => hsp.Hall)
                .WithMany(h => h.HallsExtrasPrices)
                .HasForeignKey(hsp => hsp.HallId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(hs => hs.Extra)
                .WithMany(s => s.HallsExtrasPrices)
                .HasForeignKey(hs => hs.ExtraId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<BookingHall>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity
                .HasOne(bh => bh.Hall).WithMany(h => h.Bookings);
            entity
                .HasMany(b => b.BookingExtras)
                .WithOne(s => s.BookingHall)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
    
    public DbSet<Hall> Halls => Set<Hall>();

    public DbSet<Extra> Extras => Set<Extra>();
    
    public DbSet<HallExtraPrice> HallExtraPrices => Set<HallExtraPrice>();
    
    public DbSet<BookingHall> BookingHalls => Set<BookingHall>();
    
    public DbSet<BookingExtra> BookingExtras => Set<BookingExtra>();

    public DbSet<RateRule> RateRules => Set<RateRule>();
};