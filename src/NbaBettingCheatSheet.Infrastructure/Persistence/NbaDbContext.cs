using Microsoft.EntityFrameworkCore;
using NbaBettingCheatSheet.Domain.Entities;

namespace NbaBettingCheatSheet.Infrastructure.Persistence;

public class NbaDbContext(DbContextOptions<NbaDbContext> options) : DbContext(options)
{
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Game> Games => Set<Game>();
    public DbSet<OddsSnapshot> OddsSnapshots => Set<OddsSnapshot>();
    public DbSet<Injury> Injuries => Set<Injury>();
    public DbSet<TeamStatistic> TeamStatistics => Set<TeamStatistic>();
    public DbSet<PlayerStatistic> PlayerStatistics => Set<PlayerStatistic>();
    public DbSet<BettingTrend> BettingTrends => Set<BettingTrend>();
    public DbSet<AiSummary> AiSummaries => Set<AiSummary>();
    public DbSet<GameNews> GameNews => Set<GameNews>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Team>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ExternalId).IsUnique();
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Abbreviation).HasMaxLength(10);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Conference).HasMaxLength(50);
            entity.Property(e => e.Division).HasMaxLength(50);
        });

        modelBuilder.Entity<Player>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ExternalId).IsUnique();
            entity.HasOne(e => e.Team)
                .WithMany(t => t.Players)
                .HasForeignKey(e => e.TeamId);
        });

        modelBuilder.Entity<Game>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ExternalId).IsUnique();
            entity.HasIndex(e => e.ScheduledAt);
            entity.HasIndex(e => e.Status);
            entity.HasOne(e => e.HomeTeam)
                .WithMany(t => t.HomeGames)
                .HasForeignKey(e => e.HomeTeamId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.AwayTeam)
                .WithMany(t => t.AwayGames)
                .HasForeignKey(e => e.AwayTeamId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OddsSnapshot>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Game)
                .WithMany(g => g.OddsSnapshots)
                .HasForeignKey(e => e.GameId);
        });

        modelBuilder.Entity<Injury>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Player)
                .WithMany()
                .HasForeignKey(e => e.PlayerId);
            entity.HasOne(e => e.Game)
                .WithMany(g => g.Injuries)
                .HasForeignKey(e => e.GameId);
        });

        modelBuilder.Entity<TeamStatistic>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Team)
                .WithMany()
                .HasForeignKey(e => e.TeamId);
            entity.HasOne(e => e.Game)
                .WithMany(g => g.TeamStatistics)
                .HasForeignKey(e => e.GameId);
        });

        modelBuilder.Entity<PlayerStatistic>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Player)
                .WithMany()
                .HasForeignKey(e => e.PlayerId);
            entity.HasOne(e => e.Game)
                .WithMany(g => g.PlayerStatistics)
                .HasForeignKey(e => e.GameId);
        });

        modelBuilder.Entity<BettingTrend>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Team)
                .WithMany()
                .HasForeignKey(e => e.TeamId);
            entity.HasOne(e => e.Game)
                .WithMany(g => g.BettingTrends)
                .HasForeignKey(e => e.GameId);
        });

        modelBuilder.Entity<AiSummary>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.GameId).IsUnique();
            entity.HasOne(e => e.Game)
                .WithOne(g => g.AiSummary)
                .HasForeignKey<AiSummary>(e => e.GameId);
        });

        modelBuilder.Entity<GameNews>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Game)
                .WithMany(g => g.News)
                .HasForeignKey(e => e.GameId);
        });
    }
}
