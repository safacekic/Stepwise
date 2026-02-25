using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Stepwise.Service.Interfaces;
using Stepwise.Service.Dtos;
using Stepwise.Service.Validators;
using System.Linq;
using Stepwise.Service.Exceptions;

namespace Stepwise.Api.Controllers;


[ApiController]
[Route("api/applications")]
public class ApplicationsController : ControllerBase
{
    private readonly IApplicationService _applicationService;
   
    public ApplicationsController(IApplicationService applicationService)
    {
        _applicationService = applicationService;
        
    }

    //1.Akışı başlatığım yer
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

    //3. Şirket Bilgileri
    [HttpPost("{processId}/company")]
    public async Task<IActionResult> SaveCompanyInfo(Guid processId, [FromBody] CompanyInfoDto dto)
    {
        try
        {
            await _applicationService.SaveCompanyInfoAsync(processId, dto);
            return Ok(new { message = "Şirket bilgileri kaydedildi." });
        }
        catch (BusinessException ex)
        {
            return StatusCode(409, new
            {
                code = "InvalidStepOrder",
                message = ex.Message

            });
        }
        catch (Exception)
        {
            return StatusCode(500, new
            {
                code = "InternalServerError",
                message = "Beklenmedik bir hata oluştu"

            });
        }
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
            partner.SharePercentage
        });
    }

    [HttpPost("{processId}/partners")]
    public async Task<IActionResult> AddPartner(Guid processId, [FromBody] PartnerDto dto)
    {
        // Mevcut partnerları alıyoruz
        var existingPartners = await _applicationService.GetAllActivePartnersAsync(processId);

        // Validator'ı constructor ile oluşturuyoruz
        var validator = new PartnerDtoValidator(existingPartners);

        // Validate
        var result = validator.Validate(dto);

        if (!result.IsValid)
        {
            return BadRequest(new
            {
                errors = result.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage })
            });
        }

        await _applicationService.AddPartnerAsync(processId, dto);
        return Ok(new { message = "Ortak eklendi" });
    }

    [HttpPut("{processId}/partners/{partnerId}")]
    public async Task<IActionResult> UpdatePartner(Guid processId, Guid partnerId, [FromBody] PartnerDto dto)
    {
        // Güncellenen partner hariç diğerlerini alıyoruz
        var existingPartners = (await _applicationService.GetAllActivePartnersAsync(processId))
            .Where(p => p.Id != partnerId)
            .ToList();

        // Validator constructor ile oluştur
        var validator = new PartnerDtoValidator(existingPartners);

        // Validate
        var result = validator.Validate(dto);

        if (!result.IsValid)
        {
            return BadRequest(new
            {
                errors = result.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage })
            });
        }

        await _applicationService.UpdatePartnerAsync(processId, partnerId, dto);
        return Ok(new { message = "Ortak güncellendi" });
    }

    [HttpDelete("{processId}/partners/{partnerId}")]
    public async Task<IActionResult> DeletePartner(Guid processId, Guid partnerId)
    {
        try
        {
            await _applicationService.SoftDeletePartnerAsync(processId, partnerId);
            return Ok(new { message = "Ortak silindi." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    // 5.Adres Ekle
    [HttpPost("{processId}/address")]
    public async Task<IActionResult> AddAddress(
        Guid processId,
        [FromBody] CreateAddressDto dto)
    {
        try
        {
            await _applicationService.AddAddressAsync(processId, dto);
            return Ok(new
            {
                messsage = "Adres başarıyla eklendi"
            });
        }
        catch (NotFoundException ex)
        {
            return NotFound(new
                { message = ex.Message });
        }
        catch (BusinessException ex)
        {
            return  Conflict(new //409 yiyen kısoım
                { message = ex.Message }); 
        }
        
    }
    //6.Adım complete
    [HttpPost("{processId}/complete")]
    public async Task<IActionResult> Complete(Guid processId)
    {
        try
        {
            await _applicationService.CompleteApplicationAsync(processId);
            return Ok("Başvuru başarıyla tamamlandı.");
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (BusinessException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
    // GET listeleme 1.
    [HttpGet]
    public async Task<IActionResult> GetCompletedApplications()
    {
        var result = await _applicationService.GetCompletedApplicationsAsync();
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
    public async Task<IActionResult> GetAllPartners(Guid processId)
    {
        var result = await _applicationService
            .GetAllActivePartnersAsync(processId);

        if (result == null)
            return NotFound();

        return Ok(result);
    }
}