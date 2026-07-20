using Microsoft.Extensions.Logging;
using NbaBettingCheatSheet.Application.Helpers;
using NbaBettingCheatSheet.Application.Interfaces;
using NbaBettingCheatSheet.Domain.Entities;
using NbaBettingCheatSheet.Domain.Enums;

namespace NbaBettingCheatSheet.Infrastructure.Seed;

public class DevSeedService(
    ITeamRepository teamRepository,
    IGameRepository gameRepository,
    ILogger<DevSeedService> logger) : IDevSeedService
{
    private static readonly (int ExternalId, string Name, string Abbr, string City, string Conference, string Division)[] SampleTeams =
    [
        (1, "Lakers", "LAL", "Los Angeles", "West", "Pacific"),
        (2, "Nuggets", "DEN", "Denver", "West", "Northwest"),
        (3, "Warriors", "GSW", "Golden State", "West", "Pacific"),
        (4, "Suns", "PHX", "Phoenix", "West", "Pacific"),
        (5, "Heat", "MIA", "Miami", "East", "Southeast"),
        (6, "Celtics", "BOS", "Boston", "East", "Atlantic"),
    ];

    public async Task SeedSampleGamesAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Seeding sample teams and games for local development");

        var teamIds = new Dictionary<int, Guid>();
        var now = DateTime.UtcNow;

        foreach (var sample in SampleTeams)
        {
            var existing = await teamRepository.GetByExternalIdAsync(sample.ExternalId, cancellationToken);
            var team = new Team
            {
                Id = existing?.Id ?? Guid.NewGuid(),
                ExternalId = sample.ExternalId,
                Name = sample.Name,
                Abbreviation = sample.Abbr,
                City = sample.City,
                Conference = sample.Conference,
                Division = sample.Division,
                CreatedAt = existing?.CreatedAt ?? now,
                UpdatedAt = now,
            };

            await teamRepository.UpsertTeamAsync(team, cancellationToken);
            teamIds[sample.ExternalId] = team.Id;
        }

        var eastern = GameDateHelper.GetEasternTimeZone();
        var today = GameDateHelper.GetTodayInEastern();
        var tipoffLocal = today.ToDateTime(new TimeOnly(19, 30));
        var tipoffUtc = TimeZoneInfo.ConvertTimeToUtc(tipoffLocal, eastern);

        var matchups = new (int ExternalId, int AwayExternalId, int HomeExternalId, int HourOffset)[]
        {
            (9001, 1, 2, 0),
            (9002, 3, 4, 2),
            (9003, 5, 6, 4),
        };

        foreach (var matchup in matchups)
        {
            await gameRepository.UpsertGameAsync(new Game
            {
                Id = Guid.NewGuid(),
                ExternalId = matchup.ExternalId,
                AwayTeamId = teamIds[matchup.AwayExternalId],
                HomeTeamId = teamIds[matchup.HomeExternalId],
                ScheduledAt = tipoffUtc.AddHours(matchup.HourOffset),
                Status = GameStatus.Scheduled,
                Season = today.Year.ToString(),
                CreatedAt = now,
                UpdatedAt = now,
            }, cancellationToken);
        }
    }
}
