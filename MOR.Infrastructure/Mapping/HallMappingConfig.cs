using Mapster;
using MOR.Application.Models.Commands.Hall;
using MOR.Application.Models.Dtos;
using MOR.Domain.Entities;

namespace MOR.Infrastructure.Mapping;

public sealed class HallMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Hall, HallDto>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest.Capacity, src => src.Capacity)
            .Map(dest => dest.HourPrice, src => src.HourPrice)
            .Map(dest => dest.Services, src => src.HallsExtrasPrices);

        config.NewConfig<CreateHallCommand, Hall>()
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest.Capacity, src => src.Capacity)
            .Map(dest => dest.HourPrice, src => src.HourPrice);
    }
}