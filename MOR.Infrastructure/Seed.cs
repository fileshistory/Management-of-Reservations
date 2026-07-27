using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MOR.Application.Interfaces.Data;
using MOR.Domain;
using MOR.Domain.Entities;
using MOR.Infrastructure.Identity.Models;

namespace MOR.Infrastructure;

public class Seed
{
    private readonly IApplicationDbContext context;
    private readonly RoleManager<ApplicationRole> roleManager;
    private readonly UserManager<ApplicationUser> userManager;

    public Seed(
        IApplicationDbContext context,
        RoleManager<ApplicationRole> roleManager,
        UserManager<ApplicationUser> userManager)
    {
        this.context = context;
        this.roleManager = roleManager;
        this.userManager = userManager;
    }
    
    public async Task SeedSystemUsersAsync()
    {
        var user = await userManager.FindByEmailAsync(AppSettings.DefaultSystemUser.Email);

        if (user is null)
        {
            user = new ApplicationUser
            {
                Email = AppSettings.DefaultSystemUser.Email,
                UserName = AppSettings.DefaultSystemUser.Email
            };

            var createResult = await userManager.CreateAsync(user, AppSettings.DefaultSystemUser.Password);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException($"Unable to create user: {string.Join(", ", createResult.Errors.Select(x => x.Description))}");
            }
        }

        foreach (var roleName in new[] { DomainSettings.Roles.User, DomainSettings.Roles.Admin })
        {
            if (await userManager.IsInRoleAsync(user, roleName))
            {
                continue;
            }

            var roleResult = await userManager.AddToRoleAsync(user, roleName);
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException($"Unable to assign role '{roleName}' to user: {string.Join(", ", roleResult.Errors.Select(x => x.Description))}");
            }
        }
    }

    public async Task SeedRolesAsync()
    {
        foreach (var role in DomainSettings.Roles.ToList())
        {
            if (await roleManager.RoleExistsAsync(role))
            {
                continue;
            }
            
            await roleManager.CreateAsync(new ApplicationRole(role));
        }
    }
    
    public async Task SeedTestDataAsync()
    {
        if (await context.Halls.AnyAsync())
        {
            return;
        }
        
        var halls = new List<Hall>
        {
            new() { Id = Guid.NewGuid(), Name = "Зал A", Capacity = 50, HourPrice = 2000 },
            new() { Id = Guid.NewGuid(), Name = "Зал B",  Capacity = 100, HourPrice = 3500 },
            new() { Id = Guid.NewGuid(), Name = "Зал C",  Capacity = 30, HourPrice = 1500 },
        };

        var extras = new List<Extra>
        {
            new() { Id = Guid.NewGuid(), Name = "Проєктор" },
            new() { Id = Guid.NewGuid(), Name = "Wi-Fi" },
            new() { Id = Guid.NewGuid(), Name = "Звук" }
        };
        
        var hallsExtrasPrices = new List<HallExtraPrice>
        {
            new() { HallId = halls[0].Id, ExtraId = extras[0].Id, Price = 500 },
            new() { HallId = halls[0].Id, ExtraId = extras[1].Id, Price = 300 },
            new() { HallId = halls[0].Id, ExtraId = extras[2].Id, Price = 700 },
            
            new() { HallId = halls[1].Id, ExtraId = extras[0].Id, Price = 500 },
            new() { HallId = halls[1].Id, ExtraId = extras[1].Id, Price = 300 },
            new() { HallId = halls[1].Id, ExtraId = extras[2].Id, Price = 700 },
            
            new() { HallId = halls[2].Id, ExtraId = extras[0].Id, Price = 500 },
            new() { HallId = halls[2].Id, ExtraId = extras[1].Id, Price = 300 },
            new() { HallId = halls[2].Id, ExtraId = extras[2].Id, Price = 700 },
        };

        var rateRules = new List<RateRule>
        {
            new () { Name = "Morning", StartTime = new TimeOnly(06, 00), EndTime = new TimeOnly(09, 00), Multiplier = -0.10m },
            new () { Name = "Peak", StartTime = new TimeOnly(12, 00), EndTime = new TimeOnly(14, 00), Multiplier = 0.15m },
            new () { Name = "Evening", StartTime = new TimeOnly(18, 00), EndTime = new TimeOnly(23, 00), Multiplier = -0.20m },
        };
        
        context.Halls.AddRange(halls);
        context.Extras.AddRange(extras);
        context.HallExtraPrices.AddRange(hallsExtrasPrices);
        context.RateRules.AddRange(rateRules);
        
        await context.SaveChangesAsync();
    }
}