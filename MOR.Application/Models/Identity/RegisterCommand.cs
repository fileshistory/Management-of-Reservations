namespace MOR.Application.Models.Identity;

public record RegisterCommand
{
    public string Email { get; set; }
    public string Password { get; set; }
}