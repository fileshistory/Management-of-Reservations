using Microsoft.AspNetCore.Identity;
using MOR.Application.Models.Identity;
using MOR.Domain;
using MOR.Infrastructure.Identity.Models;

namespace MOR.Infrastructure.Identity;

public class IdentityService
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly JwtTokenService jwtTokenService;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        JwtTokenService jwtTokenService)
    {
        this.userManager = userManager;
        this.jwtTokenService = jwtTokenService;
    }
    
    public async Task<AuthResult> RegisterAsync(RegisterCommand command)
    {
        var user = new ApplicationUser
        {
            Email = command.Email,
            UserName = command.Email
        };

        var result = await userManager.CreateAsync(user, command.Password);

        if (!result.Succeeded)
        {
            return AuthResult.Failed(result.Errors.Select(e => e.Description));
        }

        await userManager.AddToRoleAsync(user, DomainSettings.Roles.User);

        string token = jwtTokenService.CreateToken(new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            Roles = [DomainSettings.Roles.User],
        });

        return AuthResult.Success(token);
    }

    public async Task<AuthResult> LoginAsync(LoginCommand command)
    {
        var user = await userManager.FindByEmailAsync(command.Email);
        
        if (user == null)
        {
            return AuthResult.Failed("Invalid credentials");
        }

        if (!await userManager.CheckPasswordAsync(user, command.Password))
        {
            return AuthResult.Failed("Invalid credentials");
        }

        var roles = await userManager.GetRolesAsync(user);
        
        string token = jwtTokenService.CreateToken(new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            Roles = roles
        });
        
        return AuthResult.Success(token);
    }
}