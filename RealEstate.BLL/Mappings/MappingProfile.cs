using AutoMapper;
using RealEstate.BLL.DTOs.Property;
using RealEstate.Core.Entities;

namespace RealEstate.BLL.Mappings;

public sealed class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Property, PropertyDto>()
            .ForMember(d => d.ImageUrls, opt => opt.MapFrom(s => s.Images.Select(i => i.Url)))
            .ForMember(d => d.MetroStationIds, opt => opt.MapFrom(s => s.PropertyMetroStations.Select(ms => ms.MetroStationId)))
            .ForMember(d => d.Title, opt => opt.Ignore())
            .ForMember(d => d.Description, opt => opt.Ignore());
    }
}
