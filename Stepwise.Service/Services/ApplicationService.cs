using Stepwise.Common.Enums;
using Stepwise.Data.Entities;
using Stepwise.Repositories.Interfaces;
using Stepwise.Service.Interfaces;

namespace Stepwise.Service.Services;

public class ApplicationService : IApplicationService
{
    private readonly IApplicationRepository _repository;

    public ApplicationService(IApplicationRepository repository)
    {
        _repository = repository;
    }
    
    //Yeni bir başvuru olusturma kararı, akıs burada baslar
    public async Task<Guid> StartApplicationAsync()
    {
        var application = new CompanyApplication
        {
            Id = Guid.NewGuid(),
            ProcessId = Guid.NewGuid(),
            Status = ApplicationStatus.InProgress,
            CurrentStep = 1,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await _repository.AddAsync(application);

        return application.ProcessId;
    }
}