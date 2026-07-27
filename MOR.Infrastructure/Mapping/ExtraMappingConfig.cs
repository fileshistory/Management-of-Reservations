using Mapster;
using MOR.Application.Models.Dtos;
using MOR.Domain.Entities;

namespace MOR.Infrastructure.Mapping;

public class ExtraMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Extra, ExtraDto>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.Name, src => src.Name);
        
        config.NewConfig<HallExtraPrice, ExtraPriceDto>()
            .Map(dest => dest.Id, src => src.Extra.Id)
            .Map(dest => dest.Name, src => src.Extra.Name)
            .Map(dest => dest.Price, src => src.Price);
    }
}