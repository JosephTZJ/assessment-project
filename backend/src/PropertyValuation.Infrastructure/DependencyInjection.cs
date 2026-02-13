using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PropertyValuation.Domain.Interfaces;
using PropertyValuation.Infrastructure.Data;
using PropertyValuation.Infrastructure.Repositories;

namespace PropertyValuation.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseInMemoryDatabase("PropertyValuationDb"));

        services.AddScoped<IPropertyTypeRepository, PropertyTypeRepository>();
        services.AddScoped<IValuationRequestRepository, ValuationRequestRepository>();

        return services;
    }
}
