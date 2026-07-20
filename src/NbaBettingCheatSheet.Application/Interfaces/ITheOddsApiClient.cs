namespace NbaBettingCheatSheet.Application.Interfaces;

public interface ITheOddsApiClient
{
    Task<bool> IsConfiguredAsync(CancellationToken cancellationToken = default);
}
