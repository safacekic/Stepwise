using Stepwise.Service.Dtos;
namespace Stepwise.Service.Interfaces;

public interface IApplicationService
{
    Task<Guid> StartApplicationAsync();
    Task SaveAsync(Guid processId, ContanctInfoDto request);
    Task SaveCompanyInfoAsync(Guid processId, CompanyInfoDto request);
}
