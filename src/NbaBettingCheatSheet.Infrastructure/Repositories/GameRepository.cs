using Microsoft.EntityFrameworkCore;
using NbaBettingCheatSheet.Application.Interfaces;
using NbaBettingCheatSheet.Domain.Entities;
using NbaBettingCheatSheet.Infrastructure.Persistence;

namespace NbaBettingCheatSheet.Infrastructure.Repositories;

public class GameRepository(NbaDbContext dbContext) : IGameRepository
{
    public async Task<IReadOnlyList<Game>> GetGamesForDateRangeAsync(
        DateTime startUtc,
        DateTime endUtc,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Games
            .AsNoTracking()
            .Include(g => g.HomeTeam)
            .Include(g => g.AwayTeam)
            .Where(g => g.ScheduledAt >= startUtc && g.ScheduledAt <= endUtc)
            .OrderBy(g => g.ScheduledAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Game?> GetByExternalIdAsync(
        int externalId,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Games
            .FirstOrDefaultAsync(g => g.ExternalId == externalId, cancellationToken);
    }

    public async Task UpsertGameAsync(
        Game game,
        CancellationToken cancellationToken = default)
    {
        var existing = await dbContext.Games
            .FirstOrDefaultAsync(g => g.ExternalId == game.ExternalId, cancellationToken);

        if (existing is null)
        {
            dbContext.Games.Add(game);
        }
        else
        {
            existing.HomeTeamId = game.HomeTeamId;
            existing.AwayTeamId = game.AwayTeamId;
            existing.ScheduledAt = game.ScheduledAt;
            existing.Status = game.Status;
            existing.HomeScore = game.HomeScore;
            existing.AwayScore = game.AwayScore;
            existing.Season = game.Season;
            existing.UpdatedAt = DateTime.UtcNow;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
