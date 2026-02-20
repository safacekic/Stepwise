using Microsoft.AspNetCore.Mvc;
using Stepwise.Service.Interfaces;
using Stepwise.Service.Dtos;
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
        await _applicationService.SaveCompanyInfoAsync(processId, dto);
        return Ok(new { message = "Şirket bilgileri kaydedildi." });
    }
}