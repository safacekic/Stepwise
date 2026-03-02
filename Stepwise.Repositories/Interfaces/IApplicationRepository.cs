using Stepwise.Data.Entities;

namespace Stepwise.Repositories.Interfaces;

public interface IApplicationRepository
{
    Task<CompanyApplication> AddAsync(CompanyApplication application);
    Task<CompanyApplication?> GetByProcessIdAsync(Guid processId);
    Task UpdateAsync(CompanyApplication application);
    Task <List<CompanyApplication>> GetCompletedAsync();
    
    Task<CompanyApplication?> GetCompletedWithDetailsAsync(Guid applicationId);
    
    Task<(List<CompanyApplication> Items, int TotalCount)> GetCompletedPagedAsync(int page, int pageSize);
}