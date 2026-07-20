namespace NbaBettingCheatSheet.Application.Interfaces;

public interface IGameRepository
{
    Task<IReadOnlyList<Domain.Entities.Game>> GetGamesForDateRangeAsync(
        DateTime startUtc,
        DateTime endUtc,
        CancellationToken cancellationToken = default);

    Task<Domain.Entities.Game?> GetByExternalIdAsync(
        int externalId,
        CancellationToken cancellationToken = default);

    Task UpsertGameAsync(
        Domain.Entities.Game game,
        CancellationToken cancellationToken = default);
}
