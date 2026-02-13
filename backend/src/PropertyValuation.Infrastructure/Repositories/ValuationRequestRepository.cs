using Microsoft.EntityFrameworkCore;
using PropertyValuation.Domain.Entities;
using PropertyValuation.Domain.Interfaces;
using PropertyValuation.Infrastructure.Data;

namespace PropertyValuation.Infrastructure.Repositories;

public class ValuationRequestRepository : IValuationRequestRepository
{
    private readonly AppDbContext _context;

    public ValuationRequestRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ValuationRequest>> GetAllAsync()
    {
        return await _context.ValuationRequests
            .AsNoTracking()
            .Include(vr => vr.PropertyType)
            .OrderByDescending(vr => vr.RequestDate)
            .ToListAsync();
    }

    public async Task<ValuationRequest?> GetByIdAsync(int id)
    {
        return await _context.ValuationRequests
            .Include(vr => vr.PropertyType)
            .FirstOrDefaultAsync(vr => vr.Id == id);
    }

    public async Task<ValuationRequest> CreateAsync(ValuationRequest entity)
    {
        _context.ValuationRequests.Add(entity);
        await _context.SaveChangesAsync();
        
        // Reload with navigation property
        await _context.Entry(entity)
            .Reference(vr => vr.PropertyType)
            .LoadAsync();

        return entity;
    }

    public async Task UpdateAsync(ValuationRequest entity)
    {
        _context.ValuationRequests.Update(entity);
        await _context.SaveChangesAsync();
    }
}
