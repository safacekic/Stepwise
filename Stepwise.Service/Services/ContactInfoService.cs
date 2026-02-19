using Stepwise.Application.Repositories;
using Stepwise.Data.Entities;
using Stepwise.Repositories.Interfaces;
using Stepwise.Service.Dtos;

namespace Stepwise.Application.Services;

public class ContactInfoService : IContactInfoService
{
    private readonly IApplicationRepository _applicationRepository;
    private readonly IContactInfoRepository _contactInfoRepository;

    public ContactInfoService(
        IApplicationRepository applicationRepository,
        IContactInfoRepository contactInfoRepository)
    {
        _applicationRepository = applicationRepository;
        _contactInfoRepository = contactInfoRepository;
    }

    public async Task SaveAsync(Guid processId, ContanctInfoDto request)
    {
        var application =
            await _applicationRepository.GetByProcessIdAsync(processId);

        if (application == null)
            throw new Exception("Başvuru bulunamadı");

        // NICE-TO-HAVE: step kontrolü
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