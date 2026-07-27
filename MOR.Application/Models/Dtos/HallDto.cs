namespace MOR.Application.Models.Dtos;

public record HallDto
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public int Capacity { get; set; }
    public decimal HourPrice { get; set; }
    public IEnumerable<ExtraPriceDto> Services { get; set; } = [];
}