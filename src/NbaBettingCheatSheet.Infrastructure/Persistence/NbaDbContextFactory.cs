using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace NbaBettingCheatSheet.Infrastructure.Persistence;

public class NbaDbContextFactory : IDesignTimeDbContextFactory<NbaDbContext>
{
    public NbaDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../NbaBettingCheatSheet.Api"))
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<NbaDbContext>();
        optionsBuilder.UseNpgsql(configuration.GetConnectionString("Default"));

        return new NbaDbContext(optionsBuilder.Options);
    }
}
