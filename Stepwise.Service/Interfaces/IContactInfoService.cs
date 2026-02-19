using Stepwise.Service.Dtos;

namespace Stepwise.Application.Services;

public interface IContactInfoService
{
    Task SaveAsync(Guid processId, ContanctInfoDto request);
}