using Microsoft.AspNetCore.Mvc;
using NbaBettingCheatSheet.Application.Interfaces;

namespace NbaBettingCheatSheet.Api.Controllers;

[ApiController]
[Route("api/v1/admin/sync")]
public class AdminSyncController(IGameSyncService gameSyncService) : ControllerBase
{
    [HttpPost("today")]
    public async Task<IActionResult> SyncToday(CancellationToken cancellationToken)
    {
        await gameSyncService.SyncTodayGamesAsync(cancellationToken);
        return Ok(new { message = "Today's games synced successfully." });
    }
}
