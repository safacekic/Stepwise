using Microsoft.EntityFrameworkCore;
using Stepwise.Data;
using Stepwise.Data.Entities;
using Stepwise.Repositories.Interfaces;

namespace Stepwise.Repositories.Repositories;

public class PartnerRepository : IPartnerRepository
{
    private readonly AppDbContext _context;

    public PartnerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Partner>> GetAllByApplicationIdAsync(Guid applicationId)
    {
        return await _context.Partners
            .Where(p => p.ApplicationId == applicationId && !p.IsDeleted)
            .ToListAsync();
    }

    public async Task<Partner?> GetByIdAsync(Guid partnerId)
    {
        return await _context.Partners.FirstOrDefaultAsync(p => p.Id == partnerId);
    }

    public async Task AddAsync(Partner partner)
    {
        _context.Partners.Add(partner);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Partner partner)
    {
        _context.Partners.Update(partner);
        await _context.SaveChangesAsync();
    }
}