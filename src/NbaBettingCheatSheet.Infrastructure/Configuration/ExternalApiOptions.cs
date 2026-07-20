namespace NbaBettingCheatSheet.Infrastructure.Configuration;

public class BallDontLieOptions
{
    public const string SectionName = "BallDontLie";

    public string BaseUrl { get; set; } = "https://api.balldontlie.io/v1";
    public string? ApiKey { get; set; }
}

public class TheOddsApiOptions
{
    public const string SectionName = "TheOddsApi";

    public string BaseUrl { get; set; } = "https://api.the-odds-api.com/v4";
    public string? ApiKey { get; set; }
}
