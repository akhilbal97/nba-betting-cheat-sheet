namespace NbaBettingCheatSheet.Domain.Entities;

public class GameNews
{
    public Guid Id { get; set; }
    public Guid GameId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string SourceUrl { get; set; } = string.Empty;
    public string SourceName { get; set; } = string.Empty;
    public DateTime PublishedAt { get; set; }

    public Game Game { get; set; } = null!;
}
