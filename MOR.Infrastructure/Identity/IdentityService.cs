using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using MOR.Application.Models.Identity;
using MOR.Domain;
using MOR.Infrastructure.Identity.Models;

namespace MOR.Infrastructure.Identity;

public class IdentityService
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly JwtTokenService jwtTokenService;
    private readonly ILogger<IdentityService> logger;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        JwtTokenService jwtTokenService, ILogger<IdentityService> logger)
    {
        this.userManager = userManager;
        this.jwtTokenService = jwtTokenService;
        this.logger = logger;
    }
    
    public async Task<AuthResult> RegisterAsync(RegisterCommand command)
    {
        logger.LogInformation("User registration attempt. Email: {Email}", command.Email);

        var user = new ApplicationUser
        {
            Email = command.Email,
            UserName = command.Email
        };

        var result = await userManager.CreateAsync(user, command.Password);

        if (!result.Succeeded)
        {
            logger.LogWarning("User registration failed. Email: {Email}. Errors: {Errors}", command.Email, result.Errors.Select(e => e.Description));

            return AuthResult.Failed(result.Errors.Select(e => e.Description));
        }

        await userManager.AddToRoleAsync(user, DomainSettings.Roles.User);

        logger.LogInformation("User registered successfully. UserId: {UserId}, Email: {Email}", user.Id, user.Email);

        string token = jwtTokenService.CreateToken(new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            Roles = [DomainSettings.Roles.User],
        });

        logger.LogDebug("JWT token created. UserId: {UserId}", user.Id);

        return AuthResult.Success(token);
    }

    public async Task<AuthResult> LoginAsync(LoginCommand command)
    {
        logger.LogInformation("User login attempt. Email: {Email}", command.Email);
        
        var user = await userManager.FindByEmailAsync(command.Email);
        
        if (user == null)
        {
            logger.LogWarning("User login failed with Invalid credentials. Email: {Email}.", command.Email);
            
            return AuthResult.Failed("Invalid credentials");
        }

        if (!await userManager.CheckPasswordAsync(user, command.Password))
        {
            logger.LogWarning("User login failed with Invalid credentials. Email: {Email}.", command.Email);
            
            return AuthResult.Failed("Invalid credentials");
        }

        var roles = await userManager.GetRolesAsync(user);
        
        string token = jwtTokenService.CreateToken(new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            Roles = roles
        });
        
        logger.LogInformation("User login successfully. UserId: {UserId}, Email: {Email}", user.Id, user.Email);
        
        return AuthResult.Success(token);
    }
}