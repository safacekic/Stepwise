using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Stepwise.Service.Interfaces;
using Stepwise.Service.Dtos;
using Stepwise.Service.Validators;
using System.Linq;
using Stepwise.Common.Exceptions;
using FluentValidation;
using FluentValidation.Results;
using Stepwise.Service.Validators;


namespace Stepwise.Api.Controllers;


[ApiController]
[Route("api/applications")]
public class ApplicationsController : ControllerBase
{
    private readonly IApplicationService _applicationService;
    private readonly PartnerDtoValidator _partnerDtoValidator;
   
    public ApplicationsController(IApplicationService applicationService, PartnerDtoValidator partnerDtoValidator)
    {
        _applicationService = applicationService;
        _partnerDtoValidator = partnerDtoValidator;

    }

    //1.Akışı başlatığım yer Start
    [HttpPost("start")]
    public async Task<IActionResult> Start()
    {
        var processId = await _applicationService.StartApplicationAsync();
        return Ok(new { processId });
    }
    //2.iletişim bilgisi 
    [HttpPost("{processId}/contact")]
    public async Task<IActionResult> SaveContactInfo(
        Guid processId,
        [FromBody] ContanctInfoDto dto)
    {
        await _applicationService.SaveAsync(processId, dto);
        return Ok(new { message = "İletişim bilgileri kaydedildi" });
    }

    //3.Şirket Bilgisi
    [HttpPost("{processId}/company")]
    public async Task<IActionResult> SaveCompanyInfo(Guid processId, [FromBody] CompanyInfoDto dto)
    {
            await _applicationService.SaveCompanyInfoAsync(processId, dto);
            return Ok(new { message = "Şirket bilgileri kaydedildi." });
        
    }
    
    // Adım 4 – Partner CRUD
    [HttpGet("{processId}/partners")]
    public async Task<IActionResult> GetPartners(Guid processId)
    {
        var partners = await _applicationService.GetPartnersAsync(processId);
        
        return Ok(partners.Select(e => new
        {
            e.ApplicationId,
            e.IdentityNumber,
            e.Name,
            e.SharePercentage
        }));
    }

    [HttpGet("{processId}/partners/{partnerId}")]
    public async Task<IActionResult> GetPartner(Guid processId, Guid partnerId)
    {
        var partner = await _applicationService.GetPartnerByIdAsync(processId, partnerId);
        
        if (partner == null)
            return NotFound("Partner bulunamadi");
        
        return Ok(new
        {
            partner.ApplicationId,
            partner.IdentityNumber,
            partner.Name,
            partner.SharePercentage,
            partner.Email,
            partner.PhoneNumber
        });
    }

    [HttpPost("{processId}/partners")]
    public async Task<IActionResult> AddPartner(Guid processId, [FromBody] PartnerDto dto)
    {
       
        // mevcut partnerları al
        var existingPartners = await _applicationService.GetAllActivePartnersAsync(processId) ?? new List<PartnerDto>();
        _partnerDtoValidator.ValidateTotalShare(existingPartners, dto);

        
        await _applicationService.AddPartnerAsync(processId, dto);
        return Ok(new { message = "Ortak eklendi" });
    }

    [HttpPut("{processId}/partners/{partnerId}")]
    public async Task<IActionResult> UpdatePartner(Guid processId, Guid partnerId, [FromBody] PartnerDto dto)
    {
       
       
       var existingPartners = (await _applicationService.GetAllActivePartnersAsync(processId))
           .Where(p => p.Id != partnerId)
           .ToList();

       _partnerDtoValidator.ValidateTotalShare(existingPartners, dto);

        await _applicationService.UpdatePartnerAsync(processId, partnerId, dto);
        return Ok(new { message = "Ortak güncellendi" });
    }

    [HttpDelete("{processId}/partners/{partnerId}")]
    public async Task<IActionResult> DeletePartner(Guid processId, Guid partnerId)
    {
            await _applicationService.SoftDeletePartnerAsync(processId, partnerId);
            return Ok(new { message = "Ortak silindi." });
       
    }
    // 5.Adres Ekle
    [HttpPost("{processId}/address")]
    public async Task<IActionResult> AddAddress(
        Guid processId,
        [FromBody] CreateAddressDto dto)
    {
        
            await _applicationService.AddAddressAsync(processId, dto);
            return Ok(new { message = "Adres başarıyla eklendi" });
            
        
    }
    //6.Adım complete
    [HttpPost("{processId}/complete")]
    public async Task<IActionResult> Complete(Guid processId)
    {
        
            await _applicationService.CompleteApplicationAsync(processId);
            return Ok("Başvuru başarıyla tamamlandı.");
            
        
    }
    // GET listeleme 1.
    [HttpGet]
    public async Task<IActionResult> GetCompletedApplications([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _applicationService.GetCompletedApplicationsAsync(page, pageSize);
        return Ok(result);
    }
    //Get 2.
    [HttpGet("{processId}")]
    public async Task<IActionResult> GetDetail(Guid processId)
    {
        var result = await _applicationService
            .GetCompletedApplicationDetailsAsync(processId);

        return Ok(result);
    }
    //Get 3.
    [HttpGet("{processId}/partners/all")]
    public async Task<IActionResult> GetAllPartners(Guid processId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _applicationService
            .GetActivePartnersPagedAsync(processId, page, pageSize);

        if (result == null)
            return NotFound();

        return Ok(result);
    }
}