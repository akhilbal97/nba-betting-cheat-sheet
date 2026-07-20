using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NbaBettingCheatSheet.Application.Interfaces;

namespace NbaBettingCheatSheet.Infrastructure.HostedServices;

public class GameSyncHostedService(
    IServiceScopeFactory scopeFactory,
    ILogger<GameSyncHostedService> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var syncService = scope.ServiceProvider.GetRequiredService<IGameSyncService>();
            await syncService.SyncTodayGamesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Startup game sync failed; API will serve cached or empty data");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
