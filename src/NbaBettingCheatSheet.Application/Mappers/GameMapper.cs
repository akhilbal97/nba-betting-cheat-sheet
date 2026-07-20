using NbaBettingCheatSheet.Application.DTOs;
using NbaBettingCheatSheet.Domain.Entities;

namespace NbaBettingCheatSheet.Application.Mappers;

public static class GameMapper
{
    public static GameTodayDto ToTodayDto(Game game)
    {
        return new GameTodayDto(
            game.Id,
            ToTeamSummary(game.AwayTeam),
            ToTeamSummary(game.HomeTeam),
            game.ScheduledAt,
            game.Status.ToString(),
            game.HomeScore,
            game.AwayScore);
    }

    public static TeamSummaryDto ToTeamSummary(Team team)
    {
        return new TeamSummaryDto(
            team.Id,
            team.Name,
            team.Abbreviation,
            team.City);
    }
}
