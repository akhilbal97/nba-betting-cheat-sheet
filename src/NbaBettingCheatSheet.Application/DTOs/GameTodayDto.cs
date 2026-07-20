namespace NbaBettingCheatSheet.Application.DTOs;

public record GameTodayDto(
    Guid Id,
    TeamSummaryDto AwayTeam,
    TeamSummaryDto HomeTeam,
    DateTime ScheduledAt,
    string Status,
    int? HomeScore,
    int? AwayScore);
