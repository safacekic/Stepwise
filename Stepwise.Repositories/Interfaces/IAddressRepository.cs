using Stepwise.Data.Entities;

namespace Stepwise.Repositories.Interfaces;

public interface IAddressRepository
{
    Task<Address?>GetByApplicationIdAsync(Guid applicationId);
    Task AddAsync (Address address);
}