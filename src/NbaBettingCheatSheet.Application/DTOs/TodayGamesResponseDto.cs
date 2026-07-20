namespace NbaBettingCheatSheet.Application.DTOs;

public record TodayGamesResponseDto(
    DateOnly Date,
    string TimeZone,
    IReadOnlyList<GameTodayDto> Games);
