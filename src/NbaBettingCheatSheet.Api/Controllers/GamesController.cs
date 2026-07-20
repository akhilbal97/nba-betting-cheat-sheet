using Microsoft.AspNetCore.Mvc;
using NbaBettingCheatSheet.Application.Interfaces;

namespace NbaBettingCheatSheet.Api.Controllers;

[ApiController]
[Route("api/v1/games")]
public class GamesController(IGameService gameService) : ControllerBase
{
    [HttpGet("today")]
    public async Task<IActionResult> GetTodayGames(CancellationToken cancellationToken)
    {
        var result = await gameService.GetTodayGamesAsync(cancellationToken);
        return Ok(result);
    }
}
