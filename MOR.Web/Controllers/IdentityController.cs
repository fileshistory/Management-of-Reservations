using Microsoft.AspNetCore.Mvc;
using MOR.Application.Models.Identity;
using MOR.Infrastructure.Identity;

namespace MOR.Web.Controllers;

[ApiController]
[Route("[controller]")]
public class IdentityController : ControllerBase
{
    private readonly IdentityService identityService;

    public IdentityController(IdentityService identityService)
    {
        this.identityService = identityService;
    }

    /// <summary>
    /// Registers a new user account.
    /// </summary>
    /// <param name="command">The data required to create a new user account.</param>
    /// <returns>Authentication information for the registered user.</returns>
    [HttpPost("register")]
    public async Task<ActionResult<AuthResult>> Register([FromBody] RegisterCommand command)
    {
        return await identityService.RegisterAsync(command);
    }

    /// <summary>
    /// Authenticates a user and creates an authentication session.
    /// </summary>
    /// <param name="command">The user credentials required for authentication.</param>
    /// <returns>Authentication information for the authenticated user.</returns>
    [HttpPost("login")]
    public async Task<ActionResult<AuthResult>> Login([FromBody] LoginCommand command)
    {
        return await identityService.LoginAsync(command);
    }
}