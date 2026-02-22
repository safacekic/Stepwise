using Microsoft.EntityFrameworkCore;
using Stepwise.Data;
using Stepwise.Data.Entities;
using Stepwise.Repositories.Interfaces;


public class AddressRepository : IAddressRepository
{
    private readonly AppDbContext _context;
    
    public AddressRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Address?> GetByApplicationIdAsync(Guid applicationId)
    {
        return  _context.Addresses
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ApplicationId == applicationId);
    }

    public async Task AddAsync(Address address)
    {
        await _context.Addresses.AddAsync(address);
        await _context.SaveChangesAsync();
    }
}