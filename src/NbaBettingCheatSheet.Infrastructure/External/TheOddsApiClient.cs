using Microsoft.Extensions.Options;
using NbaBettingCheatSheet.Application.Interfaces;
using NbaBettingCheatSheet.Infrastructure.Configuration;

namespace NbaBettingCheatSheet.Infrastructure.External;

public class TheOddsApiClient(IOptions<TheOddsApiOptions> options) : ITheOddsApiClient
{
    public Task<bool> IsConfiguredAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(!string.IsNullOrWhiteSpace(options.Value.ApiKey));
    }
}
