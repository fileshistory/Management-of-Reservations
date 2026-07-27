namespace MOR.Application.Models.Identity;

public record LoginCommand
{
    public string Email { get; set; }
    public string Password { get; set; }
}