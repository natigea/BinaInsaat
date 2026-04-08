using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RealEstate.BLL.Mappings;
using RealEstate.BLL.Options;
using RealEstate.BLL.Services.Implementations;
using RealEstate.BLL.Services.Interfaces;
using RealEstate.DAL;

namespace RealEstate.BLL;

public static class DependencyInjection
{
    public static IServiceCollection AddBll(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDal(configuration);
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddSingleton<IMapper>(sp =>
        {
            var loggerFactory = sp.GetRequiredService<ILoggerFactory>();
            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>(), loggerFactory);
            return config.CreateMapper();
        });

        services.AddScoped<IPropertyService, PropertyService>();
        services.AddScoped<IUserService, UserService>();

        return services;
    }
}
