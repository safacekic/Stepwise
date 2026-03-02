using Stepwise.Data.Entities;
using Stepwise.Service.Dtos;
namespace Stepwise.Service.Interfaces;

public interface IApplicationService
{
    Task<Guid> StartApplicationAsync();
    Task SaveAsync(Guid processId, ContanctInfoDto request);
    Task SaveCompanyInfoAsync(Guid processId, CompanyInfoDto request);
    
    Task<List<Partner>> GetPartnersAsync(Guid processId);
    Task<Partner?> GetPartnerByIdAsync(Guid processId, Guid partnerId);
    Task AddPartnerAsync(Guid processId, PartnerDto dto);
    Task UpdatePartnerAsync(Guid processId, Guid partnerId, PartnerDto dto);
   
    Task AddAddressAsync (Guid processId, CreateAddressDto dto);
    //Complete için aynı repo kullandık
    Task CompleteApplicationAsync(Guid processId);
    //GET 1.
    Task <List<CompletedApplicationListDto>> GetCompletedApplicationsAsync();
    //Get 2.
    Task<ApplicationDetailDto>GetCompletedApplicationDetailsAsync(Guid processId);
    //Get 3. için
    Task<List<PartnerDto>?> GetAllActivePartnersAsync(Guid processId);
    //SoftDelete için
    Task SoftDeletePartnerAsync(Guid processId, Guid partnerId);
    
    //Paged
    
    Task<PagedResult<CompletedApplicationListDto>> GetCompletedApplicationsAsync(int page, int pageSize);
    Task<PagedResult<PartnerDto>> GetActivePartnersPagedAsync(Guid processId, int page, int pageSize);
}
