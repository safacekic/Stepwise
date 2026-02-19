using Microsoft.EntityFrameworkCore;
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
        _context.Applications.Add(application);
        await _context.SaveChangesAsync();
        return application;
    }

    public async Task<CompanyApplication?> GetByProcessIdAsync(Guid processId)
    {
        return await _context.Applications
            .FirstOrDefaultAsync(x => x.ProcessId == processId);
    }
    public async Task UpdateAsync(CompanyApplication application)
    {
        _context.Applications.Update(application);
        await _context.SaveChangesAsync();
    }
}