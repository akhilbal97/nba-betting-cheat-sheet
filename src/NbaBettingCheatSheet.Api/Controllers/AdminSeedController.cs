using Microsoft.AspNetCore.Mvc;
using NbaBettingCheatSheet.Application.Interfaces;

namespace NbaBettingCheatSheet.Api.Controllers;

[ApiController]
[Route("api/v1/admin/seed")]
public class AdminSeedController(
    IDevSeedService devSeedService,
    IWebHostEnvironment environment) : ControllerBase
{
    [HttpPost("sample")]
    public async Task<IActionResult> SeedSample(CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment())
        {
            return NotFound();
        }

        await devSeedService.SeedSampleGamesAsync(cancellationToken);
        return Ok(new { message = "Sample games seeded for today." });
    }
}
