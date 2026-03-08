using CryptoAnalyticsApi.DTOs;
using CryptoAnalyticsApi.Models;
using CryptoAnalyticsApi.Repositories;

namespace CryptoAnalyticsApi.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly ICryptoAnalyticsRepository _repository;

    public AnalyticsService(ICryptoAnalyticsRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<CryptoAnalytics>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<CryptoAnalytics?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<CryptoAnalytics?> GetBySymbolAsync(string symbol)
    {
        return await _repository.GetBySymbolAsync(symbol);
    }

    public async Task<CryptoAnalytics> AddAnalyticsAsync(CreateCryptoAnalyticsDto dto)
    {
        var analytics = new CryptoAnalytics
        {
            CoinName = dto.CoinName,
            Symbol = dto.Symbol,
            CurrentPrice = dto.CurrentPrice,
            MarketCap = dto.MarketCap,
            Volume24h = dto.Volume24h,
            Change24hPercent = dto.Change24hPercent,
            UpdatedAt = DateTime.UtcNow
        };

        return await _repository.AddAsync(analytics);
    }

    public async Task<AnalyticsReport?> AddReportAsync(int analyticsId, CreateAnalyticsReportDto dto)
    {
        var report = new AnalyticsReport
        {
            Title = dto.Title,
            Content = dto.Content,
            CreatedAt = DateTime.UtcNow
        };

        return await _repository.AddReportAsync(analyticsId, report);
    }

    public async Task<CryptoAnalytics?> UpdateAnalyticsAsync(int id, UpdateCryptoAnalyticsDto dto)
    {
        var analytics = new CryptoAnalytics
        {
            CoinName = dto.CoinName,
            Symbol = dto.Symbol,
            CurrentPrice = dto.CurrentPrice,
            MarketCap = dto.MarketCap,
            Volume24h = dto.Volume24h,
            Change24hPercent = dto.Change24hPercent
        };

        return await _repository.UpdateAsync(id, analytics);
    }
}