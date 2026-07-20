using NbaBettingCheatSheet.Application.DTOs;
using NbaBettingCheatSheet.Application.Helpers;
using NbaBettingCheatSheet.Application.Interfaces;
using NbaBettingCheatSheet.Application.Mappers;

namespace NbaBettingCheatSheet.Application.Services;

public class GameService(IGameRepository gameRepository) : IGameService
{
    public async Task<TodayGamesResponseDto> GetTodayGamesAsync(
        CancellationToken cancellationToken = default)
    {
        var today = GameDateHelper.GetTodayInEastern();
        var (startUtc, endUtc) = GameDateHelper.GetUtcRangeForEasternDate(today);

        var games = await gameRepository.GetGamesForDateRangeAsync(startUtc, endUtc, cancellationToken);

        return new TodayGamesResponseDto(
            today,
            GameDateHelper.EasternTimeZoneId,
            games.Select(GameMapper.ToTodayDto).ToList());
    }
}
