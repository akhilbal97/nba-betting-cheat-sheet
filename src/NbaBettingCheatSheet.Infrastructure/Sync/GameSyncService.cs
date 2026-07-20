using Microsoft.Extensions.Logging;
using NbaBettingCheatSheet.Application.External;
using NbaBettingCheatSheet.Application.Helpers;
using NbaBettingCheatSheet.Application.Interfaces;
using NbaBettingCheatSheet.Domain.Entities;
using NbaBettingCheatSheet.Domain.Enums;

namespace NbaBettingCheatSheet.Infrastructure.Sync;

public class GameSyncService(
    IBallDontLieClient ballDontLieClient,
    ITeamRepository teamRepository,
    IGameRepository gameRepository,
    ILogger<GameSyncService> logger) : IGameSyncService
{
    public async Task SyncTodayGamesAsync(CancellationToken cancellationToken = default)
    {
        var today = GameDateHelper.GetTodayInEastern();
        logger.LogInformation("Syncing NBA games for {Date} (ET)", today);

        await SyncTeamsAsync(cancellationToken);

        var externalGames = await ballDontLieClient.GetGamesByDateAsync(today, cancellationToken);
        logger.LogInformation("Fetched {Count} games from BallDontLie", externalGames.Count);

        foreach (var externalGame in externalGames)
        {
            await UpsertExternalGameAsync(externalGame, cancellationToken);
        }
    }

    private async Task SyncTeamsAsync(CancellationToken cancellationToken)
    {
        var externalTeams = await ballDontLieClient.GetTeamsAsync(cancellationToken);

        foreach (var externalTeam in externalTeams)
        {
            var existing = await teamRepository.GetByExternalIdAsync(externalTeam.Id, cancellationToken);
            var now = DateTime.UtcNow;

            await teamRepository.UpsertTeamAsync(new Team
            {
                Id = existing?.Id ?? Guid.NewGuid(),
                ExternalId = externalTeam.Id,
                Name = externalTeam.Name,
                Abbreviation = externalTeam.Abbreviation,
                City = externalTeam.City,
                Conference = externalTeam.Conference,
                Division = externalTeam.Division,
                CreatedAt = existing?.CreatedAt ?? now,
                UpdatedAt = now
            }, cancellationToken);
        }
    }

    private async Task UpsertExternalGameAsync(
        BallDontLieGame externalGame,
        CancellationToken cancellationToken)
    {
        var homeTeam = await teamRepository.GetByExternalIdAsync(externalGame.HomeTeamId, cancellationToken);
        var awayTeam = await teamRepository.GetByExternalIdAsync(externalGame.VisitorTeamId, cancellationToken);

        if (homeTeam is null || awayTeam is null)
        {
            logger.LogWarning(
                "Skipping game {ExternalId}: missing team mapping (home={HomeId}, away={AwayId})",
                externalGame.Id,
                externalGame.HomeTeamId,
                externalGame.VisitorTeamId);
            return;
        }

        var existing = await gameRepository.GetByExternalIdAsync(externalGame.Id, cancellationToken);
        var now = DateTime.UtcNow;

        await gameRepository.UpsertGameAsync(new Game
        {
            Id = existing?.Id ?? Guid.NewGuid(),
            ExternalId = externalGame.Id,
            HomeTeamId = homeTeam.Id,
            AwayTeamId = awayTeam.Id,
            ScheduledAt = ParseGameDate(externalGame.Date),
            Status = MapStatus(externalGame.Status),
            HomeScore = externalGame.HomeTeamScore,
            AwayScore = externalGame.VisitorTeamScore,
            Season = externalGame.Season,
            CreatedAt = existing?.CreatedAt ?? now,
            UpdatedAt = now
        }, cancellationToken);
    }

    private static DateTime ParseGameDate(string date)
    {
        if (DateTime.TryParse(date, out var parsed))
        {
            return DateTime.SpecifyKind(parsed, DateTimeKind.Utc);
        }

        return DateTime.UtcNow;
    }

    private static GameStatus MapStatus(string status)
    {
        return status.ToLowerInvariant() switch
        {
            "final" => GameStatus.Final,
            "in progress" or "1st qtr" or "2nd qtr" or "3rd qtr" or "4th qtr" or "halftime" => GameStatus.InProgress,
            _ => GameStatus.Scheduled
        };
    }
}
