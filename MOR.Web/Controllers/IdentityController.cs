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

    [HttpPost("register")]
    public async Task<ActionResult<AuthResult>> Register([FromBody] RegisterCommand command)
    {
        return await identityService.RegisterAsync(command);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResult>> Login([FromBody] LoginCommand command)
    {
        return await identityService.LoginAsync(command);
    }
}