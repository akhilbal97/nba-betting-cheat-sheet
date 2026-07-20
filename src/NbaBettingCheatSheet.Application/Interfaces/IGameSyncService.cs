namespace NbaBettingCheatSheet.Application.Interfaces;

public interface IGameSyncService
{
    Task SyncTodayGamesAsync(CancellationToken cancellationToken = default);
}
