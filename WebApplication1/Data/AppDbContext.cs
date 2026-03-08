using Microsoft.EntityFrameworkCore;
using CryptoAnalyticsApi.Models;

namespace CryptoAnalyticsApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<CryptoAnalytics> CryptoAnalytics => Set<CryptoAnalytics>();
    public DbSet<AnalyticsReport> AnalyticsReports => Set<AnalyticsReport>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CryptoAnalytics>()
            .HasMany(c => c.Reports)
            .WithOne(r => r.CryptoAnalytics)
            .HasForeignKey(r => r.CryptoAnalyticsId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CryptoAnalytics>().HasData(
            new CryptoAnalytics
            {
                Id = 1,
                CoinName = "Bitcoin",
                Symbol = "BTC",
                CurrentPrice = 65000,
                MarketCap = 1200000000000,
                Volume24h = 35000000000,
                Change24hPercent = 2.5m,
                UpdatedAt = new DateTime(2026, 3, 8, 10, 0, 0)
            },
            new CryptoAnalytics
            {
                Id = 2,
                CoinName = "Ethereum",
                Symbol = "ETH",
                CurrentPrice = 3200,
                MarketCap = 400000000000,
                Volume24h = 18000000000,
                Change24hPercent = -1.2m,
                UpdatedAt = new DateTime(2026, 3, 8, 10, 0, 0)
            }
        );

        modelBuilder.Entity<AnalyticsReport>().HasData(
            new AnalyticsReport
            {
                Id = 1,
                Title = "Bitcoin daily report",
                Content = "Bitcoin shows steady growth in the last 24 hours.",
                CreatedAt = new DateTime(2026, 3, 8, 11, 0, 0),
                CryptoAnalyticsId = 1
            },
            new AnalyticsReport
            {
                Id = 2,
                Title = "Ethereum review",
                Content = "Ethereum slightly decreased but keeps strong market position.",
                CreatedAt = new DateTime(2026, 3, 8, 11, 30, 0),
                CryptoAnalyticsId = 2
            }
        );
    }
}