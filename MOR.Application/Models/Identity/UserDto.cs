namespace MOR.Application.Models.Identity;

public record UserDto
{
    public Guid Id { get; set; }
    public string Email { get; set; }
    public IEnumerable<string> Roles { get; set; }
}