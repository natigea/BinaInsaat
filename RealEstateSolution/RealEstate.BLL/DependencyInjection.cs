using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.BLL.Interfaces;
using RealEstate.BLL.Mappings;
using RealEstate.BLL.Options;
using RealEstate.BLL.Services;
using RealEstate.DAL;

namespace RealEstate.BLL;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDataAccess(configuration);

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddSingleton<IMapper>(_ =>
        {
            var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            return mapperConfig.CreateMapper();
        });

        services.AddScoped<IPropertyService, PropertyService>();
        services.AddScoped<IUserService, UserService>();

        return services;
    }
}
