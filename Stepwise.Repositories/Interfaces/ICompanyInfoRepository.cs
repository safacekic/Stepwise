using Stepwise.Data.Entities;

namespace Stepwise.Repositories.Interfaces;

public interface ICompanyInfoRepository
{
    Task AddAsync(CompanyInfo company);
    Task UpdateAsync(CompanyInfo company);
    Task<CompanyInfo?> GetByApplicationIdAsync(Guid applicationId);
}