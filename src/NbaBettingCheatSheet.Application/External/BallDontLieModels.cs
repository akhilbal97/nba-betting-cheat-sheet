namespace NbaBettingCheatSheet.Application.External;

public record BallDontLieTeam(
    int Id,
    string Name,
    string Abbreviation,
    string City,
    string Conference,
    string Division);

public record BallDontLieGame(
    int Id,
    string Date,
    int HomeTeamId,
    int VisitorTeamId,
    int? HomeTeamScore,
    int? VisitorTeamScore,
    string Status,
    string Season);
