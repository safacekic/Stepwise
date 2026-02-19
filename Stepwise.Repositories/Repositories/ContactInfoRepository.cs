using Microsoft.EntityFrameworkCore;
using Stepwise.Application.Repositories;
using Stepwise.Data;
using Stepwise.Data.Entities;

namespace Stepwise.Infrastructure.Repositories;

public class ContactInfoRepository : IContactInfoRepository
{
    private readonly AppDbContext _context;

    public ContactInfoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ContactInfo?> GetByApplicationIdAsync(Guid applicationId)
    {
        return await _context.ContactInfos
            .FirstOrDefaultAsync(x => x.ApplicationId == applicationId);
    }

    public async Task AddAsync(ContactInfo contactInfo)
    {
        await _context.ContactInfos.AddAsync(contactInfo);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ContactInfo contactInfo)
    {
        _context.ContactInfos.Update(contactInfo);
        await _context.SaveChangesAsync();
    }
}