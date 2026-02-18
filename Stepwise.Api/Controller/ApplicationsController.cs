using Microsoft.AspNetCore.Mvc;
using Stepwise.Service.Interfaces;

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

    //Akışı başlatığım yer
    [HttpPost("start")]
    public async Task<IActionResult> Start()
    {
        var processId = await _applicationService.StartApplicationAsync();
        return Ok(new { processId });
    }
}