namespace NbaBettingCheatSheet.Domain.Entities;

public class Player
{
    public Guid Id { get; set; }
    public int ExternalId { get; set; }
    public Guid TeamId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Team Team { get; set; } = null!;
}
