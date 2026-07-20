namespace NbaBettingCheatSheet.Domain.Entities;

public class PlayerStatistic
{
    public Guid Id { get; set; }
    public Guid PlayerId { get; set; }
    public Guid GameId { get; set; }
    public int Points { get; set; }
    public int Assists { get; set; }
    public int Rebounds { get; set; }
    public int Steals { get; set; }
    public int Blocks { get; set; }
    public int Minutes { get; set; }

    public Player Player { get; set; } = null!;
    public Game Game { get; set; } = null!;
}
