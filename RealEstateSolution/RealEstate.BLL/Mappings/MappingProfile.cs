using AutoMapper;
using RealEstate.BLL.DTOs.User;
using RealEstate.Core.Entities;

namespace RealEstate.BLL.Mappings;

public sealed class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>();
    }
}
