using Microsoft.EntityFrameworkCore;
using Stepwise.Common.Enums;
using Stepwise.Data;
using Stepwise.Data.Entities;
using Stepwise.Repositories.Interfaces;

namespace Stepwise.Repositories.Repositories;

public class ApplicationRepository : IApplicationRepository
{
    private readonly AppDbContext _context;

    public ApplicationRepository(AppDbContext context)
    {
        _context = context;
    }
//EF ile Db'ye kayıt
    public async Task<CompanyApplication> AddAsync(CompanyApplication application)
    {
        _context.Application.Add(application);
        await _context.SaveChangesAsync();
        return application;
    }

    public async Task<CompanyApplication?> GetByProcessIdAsync(Guid processId)
    {
        // Navigation propertyleri lazy load yerine Include ile getiriyoruz
        return await _context.Application
            .Include(a => a.Partners)      // partnerleri direkt yüklüyoruz
            .Include(a => a.ContactInfo)   // ContactInfo varsa
            .Include(a => a.CompanyInfo)   // CompanyInfo varsa
            .Include(a => a.Address)       // Address varsa
            .FirstOrDefaultAsync(x => x.ProcessId == processId);
    }
    public async Task UpdateAsync(CompanyApplication application)
    {
        _context.Application.Update(application);
        await _context.SaveChangesAsync();
    }
    //GET endpoinlteri için 1.si
    public async Task<List<CompanyApplication>> GetCompletedAsync()
    {
        return await _context.Application
            .Include(x=>x.CompanyInfo)
            .Where(x=>x.Status == ApplicationStatus.Completed)
            .ToListAsync();
    }
    // Get 2.
    public async Task<CompanyApplication?> GetCompletedWithDetailsAsync(Guid processId)
    {
        return await _context.Application
            .Include(x => x.ContactInfo)
            .Include(x => x.CompanyInfo)
            .Include(x => x.Address)
            .FirstOrDefaultAsync(x =>
                x.ProcessId == processId &&
                x.Status == ApplicationStatus.Completed);
    }
}