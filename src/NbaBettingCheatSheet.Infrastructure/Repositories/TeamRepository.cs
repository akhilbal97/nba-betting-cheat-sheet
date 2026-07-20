using Microsoft.EntityFrameworkCore;
using NbaBettingCheatSheet.Application.Interfaces;
using NbaBettingCheatSheet.Domain.Entities;
using NbaBettingCheatSheet.Infrastructure.Persistence;

namespace NbaBettingCheatSheet.Infrastructure.Repositories;

public class TeamRepository(NbaDbContext dbContext) : ITeamRepository
{
    public async Task<Team?> GetByExternalIdAsync(
        int externalId,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Teams
            .FirstOrDefaultAsync(t => t.ExternalId == externalId, cancellationToken);
    }

    public async Task UpsertTeamAsync(
        Team team,
        CancellationToken cancellationToken = default)
    {
        var existing = await dbContext.Teams
            .FirstOrDefaultAsync(t => t.ExternalId == team.ExternalId, cancellationToken);

        if (existing is null)
        {
            dbContext.Teams.Add(team);
        }
        else
        {
            existing.Name = team.Name;
            existing.Abbreviation = team.Abbreviation;
            existing.City = team.City;
            existing.Conference = team.Conference;
            existing.Division = team.Division;
            existing.UpdatedAt = DateTime.UtcNow;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Team>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Teams
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .ToListAsync(cancellationToken);
    }
}
