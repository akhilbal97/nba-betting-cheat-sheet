using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NbaBettingCheatSheet.Application.External;
using NbaBettingCheatSheet.Application.Interfaces;
using NbaBettingCheatSheet.Infrastructure.Configuration;

namespace NbaBettingCheatSheet.Infrastructure.External;

public class BallDontLieClient(
    HttpClient httpClient,
    IOptions<BallDontLieOptions> options,
    ILogger<BallDontLieClient> logger) : IBallDontLieClient
{
    public async Task<IReadOnlyList<BallDontLieGame>> GetGamesByDateAsync(
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var dateString = date.ToString("yyyy-MM-dd");
        var url = $"{options.Value.BaseUrl.TrimEnd('/')}/games?dates[]={dateString}&per_page=100";

        try
        {
            var response = await httpClient.GetFromJsonAsync<BallDontLieGamesResponse>(
                url,
                cancellationToken);

            return response?.Data
                .Select(d => new BallDontLieGame(
                    d.Id,
                    d.Date,
                    d.HomeTeamId,
                    d.VisitorTeamId,
                    d.HomeTeamScore,
                    d.VisitorTeamScore,
                    d.Status,
                    d.Season.ToString()))
                .ToList() ?? [];
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to fetch games from BallDontLie for {Date}", dateString);
            return [];
        }
    }

    public async Task<IReadOnlyList<BallDontLieTeam>> GetTeamsAsync(
        CancellationToken cancellationToken = default)
    {
        var url = $"{options.Value.BaseUrl.TrimEnd('/')}/teams?per_page=100";

        try
        {
            var response = await httpClient.GetFromJsonAsync<BallDontLieTeamsResponse>(
                url,
                cancellationToken);

            return response?.Data
                .Select(d => new BallDontLieTeam(
                    d.Id,
                    d.FullName,
                    d.Abbreviation,
                    d.City,
                    d.Conference,
                    d.Division))
                .ToList() ?? [];
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to fetch teams from BallDontLie");
            return [];
        }
    }

    private sealed class BallDontLieGamesResponse
    {
        [JsonPropertyName("data")]
        public List<BallDontLieGameDto> Data { get; set; } = [];
    }

    private sealed class BallDontLieTeamsResponse
    {
        [JsonPropertyName("data")]
        public List<BallDontLieTeamDto> Data { get; set; } = [];
    }

    private sealed class BallDontLieGameDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("date")]
        public string Date { get; set; } = string.Empty;

        [JsonPropertyName("home_team_id")]
        public int HomeTeamId { get; set; }

        [JsonPropertyName("visitor_team_id")]
        public int VisitorTeamId { get; set; }

        [JsonPropertyName("home_team_score")]
        public int? HomeTeamScore { get; set; }

        [JsonPropertyName("visitor_team_score")]
        public int? VisitorTeamScore { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("season")]
        public int Season { get; set; }
    }

    private sealed class BallDontLieTeamDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("full_name")]
        public string FullName { get; set; } = string.Empty;

        [JsonPropertyName("abbreviation")]
        public string Abbreviation { get; set; } = string.Empty;

        [JsonPropertyName("city")]
        public string City { get; set; } = string.Empty;

        [JsonPropertyName("conference")]
        public string Conference { get; set; } = string.Empty;

        [JsonPropertyName("division")]
        public string Division { get; set; } = string.Empty;
    }
}
