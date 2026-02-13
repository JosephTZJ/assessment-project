using Microsoft.EntityFrameworkCore;
using PropertyValuation.Domain.Entities;
using PropertyValuation.Domain.Interfaces;
using PropertyValuation.Infrastructure.Data;

namespace PropertyValuation.Infrastructure.Repositories;

public class PropertyTypeRepository : IPropertyTypeRepository
{
    private readonly AppDbContext _context;

    public PropertyTypeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PropertyType>> GetAllActiveAsync()
    {
        return await _context.PropertyTypes
            .AsNoTracking()
            .Where(pt => pt.IsActive)
            .OrderBy(pt => pt.Name)
            .ToListAsync();
    }

    public async Task<PropertyType?> GetByIdAsync(int id)
    {
        return await _context.PropertyTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(pt => pt.Id == id);
    }

    public async Task<bool> ExistsAndIsActiveAsync(int id)
    {
        return await _context.PropertyTypes
            .AsNoTracking()
            .AnyAsync(pt => pt.Id == id && pt.IsActive);
    }
}
