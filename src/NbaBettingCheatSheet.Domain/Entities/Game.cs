using NbaBettingCheatSheet.Domain.Enums;

namespace NbaBettingCheatSheet.Domain.Entities;

public class Game
{
    public Guid Id { get; set; }
    public int ExternalId { get; set; }
    public Guid HomeTeamId { get; set; }
    public Guid AwayTeamId { get; set; }
    public DateTime ScheduledAt { get; set; }
    public GameStatus Status { get; set; }
    public int? HomeScore { get; set; }
    public int? AwayScore { get; set; }
    public string Season { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Team HomeTeam { get; set; } = null!;
    public Team AwayTeam { get; set; } = null!;
    public ICollection<OddsSnapshot> OddsSnapshots { get; set; } = [];
    public ICollection<Injury> Injuries { get; set; } = [];
    public ICollection<TeamStatistic> TeamStatistics { get; set; } = [];
    public ICollection<PlayerStatistic> PlayerStatistics { get; set; } = [];
    public ICollection<BettingTrend> BettingTrends { get; set; } = [];
    public AiSummary? AiSummary { get; set; }
    public ICollection<GameNews> News { get; set; } = [];
}
