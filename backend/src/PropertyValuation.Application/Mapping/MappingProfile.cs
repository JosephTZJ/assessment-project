using AutoMapper;
using PropertyValuation.Application.DTOs;
using PropertyValuation.Domain.Entities;

namespace PropertyValuation.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<PropertyType, PropertyTypeDto>();

        CreateMap<ValuationRequest, ValuationRequestDto>()
            .ForMember(dest => dest.PropertyTypeName,
                       opt => opt.MapFrom(src => src.PropertyType.Name))
            .ForMember(dest => dest.Status,
                       opt => opt.MapFrom(src => src.Status.ToString()));

        CreateMap<CreateValuationRequestDto, ValuationRequest>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Status, opt => opt.Ignore())
            .ForMember(dest => dest.RequestDate, opt => opt.Ignore())
            .ForMember(dest => dest.PropertyType, opt => opt.Ignore());
    }
}
