using Microsoft.AspNetCore.Identity;
using MOR.Application.Interfaces.Data;
using MOR.Domain;
using MOR.Infrastructure.Identity.Models;

namespace MOR.Infrastructure;

public class Seed
{
    private readonly IApplicationDbContext context;
    private readonly RoleManager<ApplicationRole> roleManager;

    public Seed(IApplicationDbContext context, RoleManager<ApplicationRole> roleManager)
    {
        this.context = context;
        this.roleManager = roleManager;
    }
    
    public async Task SeedAsync()
    {
        await SeedRolesAsync();
    }

    private async Task SeedRolesAsync()
    {
        var roles = new ApplicationRole[]
        {
            new ApplicationRole(DomainSettings.Roles.User),
            new ApplicationRole(DomainSettings.Roles.Admin),
        };

        foreach (var role in roles)
        {
            if (await roleManager.RoleExistsAsync(role.Name))
            {
                continue;
            }
            await roleManager.CreateAsync(role);
        }
    }
}