using NbaBettingCheatSheet.Domain.Enums;

namespace NbaBettingCheatSheet.Domain.Entities;

public class BettingTrend
{
    public Guid Id { get; set; }
    public Guid TeamId { get; set; }
    public string Season { get; set; } = string.Empty;
    public RecordScope Scope { get; set; }
    public int AtsWins { get; set; }
    public int AtsLosses { get; set; }
    public int OuOver { get; set; }
    public int OuUnder { get; set; }

    public Team Team { get; set; } = null!;
    public Game? Game { get; set; }
    public Guid? GameId { get; set; }
}
