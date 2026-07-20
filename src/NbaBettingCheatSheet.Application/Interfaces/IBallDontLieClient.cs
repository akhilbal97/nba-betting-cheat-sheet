namespace NbaBettingCheatSheet.Application.Interfaces;

public interface IBallDontLieClient
{
    Task<IReadOnlyList<External.BallDontLieGame>> GetGamesByDateAsync(
        DateOnly date,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<External.BallDontLieTeam>> GetTeamsAsync(
        CancellationToken cancellationToken = default);
}
