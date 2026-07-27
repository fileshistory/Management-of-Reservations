namespace MOR.Application.Models.Commands.Extra;

public record UpdateExtraCommand
{
    public Guid Id { get; init; }
    public string? Name { get; init; }
}