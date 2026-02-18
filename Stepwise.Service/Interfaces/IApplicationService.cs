namespace Stepwise.Service.Interfaces;

public interface IApplicationService
{
    Task<Guid> StartApplicationAsync();
}
