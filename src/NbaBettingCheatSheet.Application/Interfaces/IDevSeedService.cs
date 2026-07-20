namespace NbaBettingCheatSheet.Application.Interfaces;

public interface IDevSeedService
{
    Task SeedSampleGamesAsync(CancellationToken cancellationToken = default);
}
