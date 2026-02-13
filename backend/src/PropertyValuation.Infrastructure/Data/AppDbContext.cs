using Microsoft.EntityFrameworkCore;
using PropertyValuation.Domain.Entities;

namespace PropertyValuation.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<PropertyType> PropertyTypes => Set<PropertyType>();
    public DbSet<ValuationRequest> ValuationRequests => Set<ValuationRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PropertyType>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Code).IsRequired().HasMaxLength(10);
        });

        modelBuilder.Entity<ValuationRequest>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PropertyAddress).IsRequired().HasMaxLength(200);
            entity.Property(e => e.RequestedValue).HasPrecision(18, 2);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);

            entity.HasOne(e => e.PropertyType)
                  .WithMany()
                  .HasForeignKey(e => e.PropertyTypeId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
