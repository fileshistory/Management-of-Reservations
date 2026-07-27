namespace MOR.Application.Models.Dtos;

public record ExtraDto
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public decimal Price { get; set; }
}