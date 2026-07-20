namespace NbaBettingCheatSheet.Domain.Entities;

public class OddsSnapshot
{
    public Guid Id { get; set; }
    public Guid GameId { get; set; }
    public decimal? SpreadHome { get; set; }
    public decimal? SpreadAway { get; set; }
    public decimal? OverUnder { get; set; }
    public decimal? MoneylineHome { get; set; }
    public decimal? MoneylineAway { get; set; }
    public string Source { get; set; } = string.Empty;
    public DateTime CapturedAt { get; set; }

    public Game Game { get; set; } = null!;
}
