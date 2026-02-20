using Stepwise.Application.Repositories;
using Stepwise.Common.Enums;
using Stepwise.Data.Entities;
using Stepwise.Repositories.Interfaces;
using Stepwise.Service.Dtos;
using Stepwise.Service.Interfaces;

namespace Stepwise.Service.Services;

public class ApplicationService : IApplicationService
{
    private readonly IApplicationRepository _applicationRepository;
    private readonly IContactInfoRepository _contactInfoRepository;

    public ApplicationService(
        IApplicationRepository applicationRepository, 
        IContactInfoRepository contactInfoRepository)
    {
        _applicationRepository = applicationRepository;
        _contactInfoRepository = contactInfoRepository;
    }
    // 1.Endpoint Akısı baslat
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

        await _applicationRepository.AddAsync(application);

        return application.ProcessId;
    }
    
    // 2.Endpoint İletişim Bilgileri
    public async Task SaveAsync(Guid processId, ContanctInfoDto request)
    {
        var application =
            await _applicationRepository.GetByProcessIdAsync(processId);

        if (application == null)
            throw new Exception("Başvuru bulunamadı");

        // NICE-TO-HAVE step kontrolü
        if (application.CurrentStep < 1)
            throw new Exception("Önce akışı başlatmalısınız");

        var contactInfo =
            await _contactInfoRepository.GetByApplicationIdAsync(application.Id);

        if (contactInfo == null)
        {
            contactInfo = new ContactInfo
            {
                ApplicationId = application.Id,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber
            };

            await _contactInfoRepository.AddAsync(contactInfo);
        }
        else
        {
            contactInfo.Email = request.Email;
            contactInfo.PhoneNumber = request.PhoneNumber;

            await _contactInfoRepository.UpdateAsync(contactInfo);
        }

        // step ilerlet
        if (application.CurrentStep < 2)
        {
            application.CurrentStep = 2;
            await _applicationRepository.UpdateAsync(application);
        }
    }
}