using Mapster;
using MOR.Application.Models.Commands.Hall;
using MOR.Application.Models.Dtos;
using MOR.Domain.Entities;

namespace MOR.Infrastructure.Mapping;

public sealed class HallMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<HallExtraPrice, ExtraPriceDto>()
            .Map(dest => dest.Id, src => src.Extra.Id)
            .Map(dest => dest.Name, src => src.Extra.Name)
            .Map(dest => dest.Price, src => src.Price);
        
        config.NewConfig<Hall, HallDto>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest.Capacity, src => src.Capacity)
            .Map(dest => dest.HourPrice, src => src.HourPrice)
            .Map(dest => dest.Extras, src => src.HallsExtrasPrices);

        config.NewConfig<CreateHallCommand, Hall>()
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest.Capacity, src => src.Capacity)
            .Map(dest => dest.HourPrice, src => src.HourPrice);
    }
}