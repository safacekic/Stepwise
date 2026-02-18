using Stepwise.Data.Entities;

namespace Stepwise.Repositories.Interfaces;

public interface IApplicationRepository
{
    Task<Application> AddAsync(Application application);
    Task<Application?> GetByProcessIdAsync(Guid processId);
}