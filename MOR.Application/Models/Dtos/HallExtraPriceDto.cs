namespace MOR.Application.Models.Dtos;

public record HallExtraPriceDto
{
    public Guid Id { get; set; }
    public decimal Price { get; set; }
}