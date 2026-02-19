using Microsoft.AspNetCore.Mvc;
using Stepwise.Application.Services;
using Stepwise.Service.Interfaces;
using Stepwise.Service.Dtos;
namespace Stepwise.Api.Controllers;


[ApiController]
[Route("api/applications")]
public class ApplicationsController : ControllerBase
{
    private readonly IApplicationService _applicationService;
    private readonly IContactInfoService _contactInfoService;
    public ApplicationsController(IApplicationService applicationService, IContactInfoService contactInfoService)
    {
        _applicationService = applicationService;
        _contactInfoService = contactInfoService;
    }

    //Akışı başlatığım yer
    [HttpPost("start")]
    public async Task<IActionResult> Start()
    {
        var processId = await _applicationService.StartApplicationAsync();
        return Ok(new { processId });
    }
    //iletişim bilgisi
    [HttpPost("{processId}/contact")]
    public async Task<IActionResult> SaveContactInfo(
        Guid processId,
        [FromBody] ContanctInfoDto dto)
    {
        await _contactInfoService.SaveAsync(processId, dto);
        return Ok(new { message = "İletişim bilgileri kaydedildi" });
    }

}