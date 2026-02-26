using Stepwise.Application.Repositories;
using Stepwise.Common.Enums;
using Stepwise.Data.Entities;
using Stepwise.Repositories.Interfaces;
using Stepwise.Service.Dtos;
using Stepwise.Common.Exceptions;
using Stepwise.Service.Interfaces;

namespace Stepwise.Service.Services;

public class ApplicationService : IApplicationService
{
    private readonly IApplicationRepository _applicationRepository;
    private readonly IContactInfoRepository _contactInfoRepository;
    private readonly ICompanyInfoRepository _companyInfoRepository;
    private readonly IPartnerRepository  _partnerRepository;
    private readonly IAddressRepository _addressRepository;

    public ApplicationService(
        IApplicationRepository applicationRepository, 
        IContactInfoRepository contactInfoRepository,
        ICompanyInfoRepository companyInfoRepository,
        IPartnerRepository partnerRepository,
        IAddressRepository addressRepository)
    {
        _applicationRepository = applicationRepository;
        _contactInfoRepository = contactInfoRepository;
        _companyInfoRepository = companyInfoRepository;
        _partnerRepository = partnerRepository;
        _addressRepository = addressRepository;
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
            throw new NotFoundException("Başvuru bulunamadı");

        // step kontrolü - önce başlatılmalı
        if (application.CurrentStep < 1)
            throw new BusinessException("Önce akışı başlatmalısınız");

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

        // step ilerlet iletişim bilgisi kaydedildi
        if (application.CurrentStep < 2)
        {
            application.CurrentStep = 2;
            await _applicationRepository.UpdateAsync(application);
        }
    }
    
    // 3.CompanyInfo 
    public async Task SaveCompanyInfoAsync(Guid processId, CompanyInfoDto request)
    {
        var application = await _applicationRepository.GetByProcessIdAsync(processId);
        if (application == null)
            throw new NotFoundException("Başvuru bulunamadı");

        // Önceki adım kontrolü (ContactInfo step = 2)
        if (application.CurrentStep < 2)
            throw new BusinessException("Önce iletişim bilgilerini kaydetmelisiniz");

        var company = await _companyInfoRepository.GetByApplicationIdAsync(application.Id);
        if (company == null)
        {
            company = new CompanyInfo
            {
                ApplicationId = application.Id,
                IdentityNumber = request.IdentityNumber,
                CompanyName = request.CompanyName,
                YearsInSector = request.YearsInSector,
                Iban = request.Iban,
                Email = request.Email,
                Website = request.Website
            };
            await _companyInfoRepository.AddAsync(company);
        }
        else
        {
            company.IdentityNumber = request.IdentityNumber;
            company.CompanyName = request.CompanyName;
            company.YearsInSector = request.YearsInSector;
            company.Iban = request.Iban;
            company.Email = request.Email;
            company.Website = request.Website;

            await _companyInfoRepository.UpdateAsync(company);
        }

        // Step ilerlet (step = 3)
        if (application.CurrentStep < 3)
        {
            application.CurrentStep = 3;
            await _applicationRepository.UpdateAsync(application);
        }
    }
    
    //4.Adım partnerler
    
    public async Task<List<Partner>> GetPartnersAsync(Guid processId)
    {
        var app = await _applicationRepository.GetByProcessIdAsync(processId);
        if (app == null) throw new NotFoundException("Başvuru bulunamadı");

        return app.Partners
            .Where(p => p.IsActive)   // Soft delete edilmişleri filtrele
            .ToList();
    }

    public async Task<Partner?> GetPartnerByIdAsync(Guid processId, Guid partnerId)
    {
        var app = await _applicationRepository.GetByProcessIdAsync(processId);
        if (app == null) throw new NotFoundException("Başvuru bulunamadı");

        var partner = await _partnerRepository.GetByIdAsync(partnerId);
        if (partner == null || partner.ApplicationId != app.Id)
            throw new NotFoundException("Ortak bulunamadı");

        return partner;
    }

    public async Task AddPartnerAsync(Guid processId, PartnerDto dto)
    {
        var app = await _applicationRepository.GetByProcessIdAsync(processId);
        if (app == null) throw new NotFoundException("Başvuru bulunamadı");
        
        if (app.CurrentStep < 3) // Step kontrol: önce şirket bilgisi girilmeli
            throw new BusinessException("Önce şirket bilgilerini kaydetmelisiniz");
        
        if (app.Status == ApplicationStatus.Completed)
            throw new BusinessException("Tamamlanmış başvuru değiştirilemez.");
        
        // --- BUSINESS RULE: Toplam pay kontrolü ---
        var existingPartners = await _partnerRepository.GetAllByApplicationIdAsync(app.Id);
        var totalShare = existingPartners.Where(p => p.IsActive).Sum(p => p.SharePercentage);

        if (totalShare + dto.SharePercentage > 100)
            throw new BusinessException("Tüm ortakların payı toplamı 100’ü geçemez.");
        // ------------------------------------------

        var partner = new Partner
        {
            Id = Guid.NewGuid(),
            ApplicationId = app.Id,
            IdentityNumber = dto.IdentityNumber,
            Name = dto.Name,
            SharePercentage = dto.SharePercentage,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber
        };
        await _partnerRepository.AddAsync(partner);
        
        await RecalculatePartnerStepAsync(app.ProcessId);
        
    }

    public async Task UpdatePartnerAsync(Guid processId, Guid partnerId, PartnerDto dto)
    {
        var app = await _applicationRepository.GetByProcessIdAsync(processId);
        if (app == null) throw new NotFoundException("Başvuru bulunamadı");
        
        if (app.Status == ApplicationStatus.Completed)
            throw new BusinessException("Tamamlanmış başvuru değiştirilemez.");

        var partner = await _partnerRepository.GetByIdAsync(partnerId);
        if (partner == null || partner.ApplicationId != app.Id)
            throw new NotFoundException("Ortak bulunamadı");

        partner.IdentityNumber = dto.IdentityNumber;
        partner.Name = dto.Name;
        partner.SharePercentage = dto.SharePercentage;
        partner.Email = dto.Email;
        partner.PhoneNumber = dto.PhoneNumber;

        await _partnerRepository.UpdateAsync(partner);
        await RecalculatePartnerStepAsync(app.ProcessId);
        
        //Step
        /*var partners = await _partnerRepository
            .GetAllByApplicationIdAsync(app.Id);

        var totalShare = partners.Sum(p => p.SharePercentage);

        if (totalShare == 100 && app.CurrentStep < 4)
        {
            app.CurrentStep = 4;
            await _applicationRepository.UpdateAsync(app);
        }*/
    }

    public async Task SoftDeletePartnerAsync(Guid processId, Guid partnerId)
    {
        var app = await _applicationRepository.GetByProcessIdAsync(processId);
        if (app == null) throw new NotFoundException("Başvuru bulunamadı");
        
        if (app.Status == ApplicationStatus.Completed)
            throw new BusinessException("Tamamlanmış başvuru değiştirilemez.");

        var partner = await _partnerRepository.GetByIdAsync(partnerId);
        if (partner == null || partner.ApplicationId != app.Id)
            throw new NotFoundException("Ortak bulunamadı");
        
        //SoftDelete
        partner.SoftDelete();   
        
        await _partnerRepository.UpdateAsync(partner);
        await RecalculatePartnerStepAsync(app.ProcessId);
    }
    
    //Step düşürme için 
    
    private async Task RecalculatePartnerStepAsync(Guid processId)
    {
        var app = await _applicationRepository.GetByProcessIdAsync(processId);
        if (app == null) throw new NotFoundException("Başvuru bulunamadı.");
        
        var partners = await _partnerRepository
            .GetAllByApplicationIdAsync(app.Id);

        var totalShare = partners.Sum(p => p.SharePercentage);

        if (totalShare != 100)
        {
            //partner eksikse company geri dön
            app.CurrentStep = 3;
        }
        else
        {
            // Partner tamam → Address var mı kontrol et
            var address = await _addressRepository
                .GetByApplicationIdAsync(app.Id);
            app.CurrentStep = address != null ? 5 : 4; // Partner tamam → Address varsa 5, yoksa 4
        }

        await _applicationRepository.UpdateAsync(app);
    }
    
    // 5.Adım Adres Bilgileri
    public async Task AddAddressAsync(Guid processId, CreateAddressDto dto)
    {
        var application = await _applicationRepository
            .GetByProcessIdAsync(processId);
        if (application == null)
            throw new NotFoundException("Başvuru bulunamadı.");

        if (application.CurrentStep != 4)
            throw new BusinessException("Önce partner bilgilerini tamamlamalısınız.");

        var existingAddress = await _addressRepository
            .GetByApplicationIdAsync(application.Id);

        if (existingAddress != null)
            throw new BusinessException("Adres zaten eklenmiş.");

        var address = new Address
        {
            Id = Guid.NewGuid(),
            ApplicationId = application.Id,
            City = dto.City,
            County = dto.County,
            Neighborhood = dto.Neighborhood,
            PostalCode = dto.PostalCode,
            FullAddress = dto.FullAddress
        };

        await _addressRepository.AddAsync(address);
        
        if (application.CurrentStep < 5)
        {
            application.CurrentStep = 5;
            await _applicationRepository.UpdateAsync(application);
        }
    }
    
    //6.endpoint için Tamamlandı
    public async Task CompleteApplicationAsync(Guid processId)
    {
        var application = await _applicationRepository
            .GetByProcessIdAsync(processId);
        if (application == null)
            throw new NotFoundException("Başvuru bulunamadı");
        if (application.Status == ApplicationStatus.Completed)
            throw new BusinessException("Başvuru zaten tamamlanmış");
       
        //partner step kontrol
        var partners = await _partnerRepository
            .GetAllByApplicationIdAsync(application.Id);

        if (!partners.Any())
            throw new BusinessException("En az bir ortak eklenmelidir.");

        var totalShare = partners.Sum(p => p.SharePercentage);

        if (totalShare != 100)
            throw new BusinessException("Ortak pay toplamı 100 olmalıdır.");
       
        //Adres Step kontrol
        if (application.CurrentStep < 5)
            throw new BusinessException("Başvuru henüz tamamlanamaz, adres bilgilerini girmelisiniz.");
        
        application.Status = ApplicationStatus.Completed;
        application.CompletedAt = DateTimeOffset.UtcNow;
        
        await _applicationRepository.UpdateAsync(application);
    }
    // GeT 1.
    public async Task<List<CompletedApplicationListDto>> GetCompletedApplicationsAsync()
    {
        var applications = await _applicationRepository.GetCompletedAsync();

        return applications.Select(x => new CompletedApplicationListDto
        {
            ProcessId = x.ProcessId,
            CompanyName = x.CompanyInfo?.CompanyName,
            CompletedAt = x.CompletedAt
        }).ToList();
    }
    //Get 2.
    public async Task<ApplicationDetailDto> GetCompletedApplicationDetailsAsync(Guid processId)
    {
        var application = await _applicationRepository
            .GetCompletedWithDetailsAsync(processId);

        if (application == null)
            throw new BusinessException("Tamamlanmış başvuru bulunamadı");

        return new ApplicationDetailDto
        {
            ProcessId = application.ProcessId,
            CompletedAt = application.CompletedAt,

            Contact = application.ContactInfo == null ? null : new ContactDetailDto
            {
                Email = application.ContactInfo.Email,
                PhoneNumber = application.ContactInfo.PhoneNumber
            },

            Company = application.CompanyInfo == null ? null : new CompanyDetailDto
            {
                CompanyName = application.CompanyInfo.CompanyName,
                Iban = application.CompanyInfo.Iban
            },

            Address = application.Address == null ? null : new AddressDetailDto
            {
                City = application.Address.City,
                County = application.Address.County,
                FullAddress = application.Address.FullAddress
            }
        };
    }
    public async Task<List<PartnerDto>?> GetAllActivePartnersAsync(Guid processId)
    {
        var application = await _applicationRepository
            .GetByProcessIdAsync(processId);

        if (application == null )
            return null;

        var partners = await _partnerRepository
            .GetAllByApplicationIdAsync(application.Id);

        return partners.Select(p => new PartnerDto
        {
            Id = p.Id,
            IdentityNumber = p.IdentityNumber,
            Name = p.Name,
            SharePercentage = p.SharePercentage,
            Email = p.Email,
            PhoneNumber = p.PhoneNumber
        }).ToList();
    }
}