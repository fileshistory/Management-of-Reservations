namespace MOR.Application.Models.Dtos;

public record ExtraPriceDto
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public decimal Price { get; set; }
}