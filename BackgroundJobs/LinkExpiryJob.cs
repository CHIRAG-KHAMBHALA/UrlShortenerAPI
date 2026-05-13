using Microsoft.EntityFrameworkCore;
using UrlShortener.API.Data;

namespace UrlShortener.API.BackgroundJobs;

public class LinkExpiryJob : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<LinkExpiryJob> _logger;

    public LinkExpiryJob(IServiceScopeFactory scopeFactory,
        ILogger<LinkExpiryJob> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        _logger.LogInformation("LinkExpiryJob started.");

        while (!ct.IsCancellationRequested)
        {
            await CleanupExpiredLinks();
            await Task.Delay(TimeSpan.FromMinutes(15), ct);
        }
    }

    private async Task CleanupExpiredLinks()
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var expired = await db.ShortenedUrls
            .Where(s => s.IsActive
                && s.ExpiresAt.HasValue
                && s.ExpiresAt < DateTime.UtcNow)
            .ToListAsync();

        if (expired.Count == 0) return;

        expired.ForEach(s => s.IsActive = false);
        await db.SaveChangesAsync();

        _logger.LogInformation(
            "Deactivated {Count} expired links.", expired.Count);
    }
}