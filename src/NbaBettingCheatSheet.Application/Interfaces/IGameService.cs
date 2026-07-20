namespace NbaBettingCheatSheet.Application.Interfaces;

public interface IGameService
{
    Task<DTOs.TodayGamesResponseDto> GetTodayGamesAsync(
        CancellationToken cancellationToken = default);
}
