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
    }
}