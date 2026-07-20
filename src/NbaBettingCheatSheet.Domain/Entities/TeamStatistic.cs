using NbaBettingCheatSheet.Domain.Enums;

namespace NbaBettingCheatSheet.Domain.Entities;

public class TeamStatistic
{
    public Guid Id { get; set; }
    public Guid TeamId { get; set; }
    public Guid? GameId { get; set; }
    public string Season { get; set; } = string.Empty;
    public int GamesPlayed { get; set; }
    public int Wins { get; set; }
    public int Losses { get; set; }
    public decimal? OffensiveRating { get; set; }
    public decimal? DefensiveRating { get; set; }
    public decimal? NetRating { get; set; }
    public decimal? Pace { get; set; }
    public RecordScope Scope { get; set; }

    public Team Team { get; set; } = null!;
    public Game? Game { get; set; }
}
