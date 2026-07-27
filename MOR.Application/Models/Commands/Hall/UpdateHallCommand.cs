using MOR.Application.Models.Dtos;

namespace MOR.Application.Models.Commands.Hall;

public record UpdateHallCommand
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public int? Capacity { get; set; }
    public decimal? HourPrice { get; set; }

    public ICollection<HallExtraPriceDto>? Extras { get; set; }
}