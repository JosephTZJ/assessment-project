using PropertyValuation.Domain.Entities;

namespace PropertyValuation.Infrastructure.Data;

public static class DataSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (context.PropertyTypes.Any())
            return;

        context.PropertyTypes.AddRange(
            new PropertyType { Id = 1, Name = "Residential", Code = "RES", IsActive = true },
            new PropertyType { Id = 2, Name = "Commercial", Code = "COM", IsActive = true },
            new PropertyType { Id = 3, Name = "Industrial", Code = "IND", IsActive = true }
        );

        context.SaveChanges();
    }
}
