using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NbaBettingCheatSheet.Application.Interfaces;
using NbaBettingCheatSheet.Application.Services;
using NbaBettingCheatSheet.Infrastructure.Configuration;
using NbaBettingCheatSheet.Infrastructure.External;
using NbaBettingCheatSheet.Infrastructure.HostedServices;
using NbaBettingCheatSheet.Infrastructure.Persistence;
using NbaBettingCheatSheet.Infrastructure.Repositories;
using NbaBettingCheatSheet.Infrastructure.Seed;
using NbaBettingCheatSheet.Infrastructure.Sync;
using Polly;
using Polly.Extensions.Http;

namespace NbaBettingCheatSheet.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<BallDontLieOptions>(
            configuration.GetSection(BallDontLieOptions.SectionName));
        services.Configure<TheOddsApiOptions>(
            configuration.GetSection(TheOddsApiOptions.SectionName));

        services.AddDbContext<NbaDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default")));

        services.AddScoped<IGameRepository, GameRepository>();
        services.AddScoped<ITeamRepository, TeamRepository>();
        services.AddScoped<IGameService, GameService>();
        services.AddScoped<IGameSyncService, GameSyncService>();
        services.AddScoped<IDevSeedService, DevSeedService>();

        services.AddHttpClient<IBallDontLieClient, BallDontLieClient>((sp, client) =>
        {
            var options = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<BallDontLieOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
            if (!string.IsNullOrWhiteSpace(options.ApiKey))
            {
                client.DefaultRequestHeaders.Add("Authorization", options.ApiKey);
            }
        })
        .AddPolicyHandler(GetRetryPolicy());

        services.AddHttpClient<ITheOddsApiClient, TheOddsApiClient>();

        services.AddHostedService<GameSyncHostedService>();

        return services;
    }

    private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(3, retryAttempt =>
                TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
    }
}
