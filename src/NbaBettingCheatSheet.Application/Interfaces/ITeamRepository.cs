namespace NbaBettingCheatSheet.Application.Interfaces;

public interface ITeamRepository
{
    Task<Domain.Entities.Team?> GetByExternalIdAsync(
        int externalId,
        CancellationToken cancellationToken = default);

    Task UpsertTeamAsync(
        Domain.Entities.Team team,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Domain.Entities.Team>> GetAllAsync(
        CancellationToken cancellationToken = default);
}
