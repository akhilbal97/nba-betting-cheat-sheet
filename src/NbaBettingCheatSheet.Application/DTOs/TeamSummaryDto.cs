namespace NbaBettingCheatSheet.Application.DTOs;

public record TeamSummaryDto(
    Guid Id,
    string Name,
    string Abbreviation,
    string City);
