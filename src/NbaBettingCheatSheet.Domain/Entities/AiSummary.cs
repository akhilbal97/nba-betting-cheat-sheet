namespace NbaBettingCheatSheet.Domain.Entities;

public class AiSummary
{
    public Guid Id { get; set; }
    public Guid GameId { get; set; }
    public string SummaryText { get; set; } = string.Empty;
    public string ModelVersion { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
    public string? PromptHash { get; set; }

    public Game Game { get; set; } = null!;
}
