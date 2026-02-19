using Stepwise.Data.Entities;

namespace Stepwise.Application.Repositories;

public interface IContactInfoRepository
{
    Task<ContactInfo?> GetByApplicationIdAsync(Guid applicationId);
    Task AddAsync(ContactInfo contactInfo);
    Task UpdateAsync(ContactInfo contactInfo);
}