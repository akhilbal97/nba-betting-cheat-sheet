using NbaBettingCheatSheet.Domain.Enums;

namespace NbaBettingCheatSheet.Domain.Entities;

public class Injury
{
    public Guid Id { get; set; }
    public Guid PlayerId { get; set; }
    public Guid? GameId { get; set; }
    public InjuryStatus Status { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }

    public Player Player { get; set; } = null!;
    public Game? Game { get; set; }
}
