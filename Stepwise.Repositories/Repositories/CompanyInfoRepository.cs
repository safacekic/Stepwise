using Microsoft.EntityFrameworkCore;
using Stepwise.Data;
using Stepwise.Data.Entities;
using Stepwise.Repositories.Interfaces;

namespace Stepwise.Repositories.Repositories;

public class CompanyInfoRepository : ICompanyInfoRepository
{
    private readonly AppDbContext _context;

    public CompanyInfoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(CompanyInfo company)
    {
        _context.CompanyInfos.Add(company);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(CompanyInfo company)
    {
        _context.CompanyInfos.Update(company);
        await _context.SaveChangesAsync();
    }

    public async Task<CompanyInfo?> GetByApplicationIdAsync(Guid applicationId)
    {
        return await _context.CompanyInfos
            .FirstOrDefaultAsync(c => c.ApplicationId == applicationId);
    }
}