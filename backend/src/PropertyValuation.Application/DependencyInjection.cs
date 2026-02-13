using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using PropertyValuation.Application.Mapping;
using PropertyValuation.Application.Services;

namespace PropertyValuation.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(MappingProfile).Assembly);
        services.AddValidatorsFromAssemblyContaining<MappingProfile>();

        services.AddScoped<IPropertyTypeService, PropertyTypeService>();
        services.AddScoped<IValuationRequestService, ValuationRequestService>();

        return services;
    }
}
