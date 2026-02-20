using Stepwise.Data.Entities;   

namespace Stepwise.Repositories.Interfaces;

public interface IPartnerRepository
{
    Task<List<Partner>> GetAllByApplicationIdAsync(Guid applicationId);
    Task<Partner?> GetByIdAsync (Guid partnerId);
    Task AddAsync (Partner partner);
    Task UpdateAsync (Partner partner);
    
}