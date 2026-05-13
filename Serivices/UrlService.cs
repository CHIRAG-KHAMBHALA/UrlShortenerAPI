using Microsoft.EntityFrameworkCore;
using UrlShortener.API.Data;
using UrlShortener.API.Helpers;
using UrlShortener.API.Models.DTOs;
using UrlShortener.API.Models.Entities;
using UrlShortener.API.Services.Interfaces;

namespace UrlShortener.API.Services;

public class UrlService : IUrlService
{
    private readonly AppDbContext _db;
    private readonly string _baseUrl;
    private readonly ILogger<UrlService> _logger;

    public UrlService(AppDbContext db, IConfiguration config,
        ILogger<UrlService> logger)
    {
        _db = db;
        _logger = logger;
        _baseUrl = config["AppSettings:BaseUrl"]!;
    }

    public async Task<ShortenUrlResponse> ShortenAsync(
        ShortenUrlRequest req, int userId)
    {
        // URL validation
        if (!Uri.TryCreate(req.OriginalUrl, UriKind.Absolute, out var uri) ||
            uri.Scheme is not ("http" or "https"))
            throw new ArgumentException(
                "Invalid URL. Must start with http:// or https://");

        // Custom alias check
        if (req.CustomAlias != null)
        {
            if (!ShortCodeGenerator.IsValidAlias(req.CustomAlias))
                throw new ArgumentException(
                    "Alias must be 3-50 chars, letters/numbers/hyphens only.");

            if (await _db.ShortenedUrls.AnyAsync(s =>
                    s.CustomAlias == req.CustomAlias))
                throw new InvalidOperationException(
                    $"Alias '{req.CustomAlias}' is already taken.");
        }

        // Collision-safe short code generation
        string shortCode;
        int attempts = 0;
        do
        {
            shortCode = ShortCodeGenerator.Generate();
            if (++attempts > 10)
                throw new Exception("Could not generate unique code. Retry.");
        }
        while (await _db.ShortenedUrls.AnyAsync(s => s.ShortCode == shortCode));

        var url = new ShortenedUrl
        {
            OriginalUrl = req.OriginalUrl,
            ShortCode = shortCode,
            CustomAlias = req.CustomAlias,
            UserId = userId,
            ExpiresAt = req.TtlInHours.HasValue
                ? DateTime.UtcNow.AddHours(req.TtlInHours.Value)
                : null
        };

        _db.ShortenedUrls.Add(url);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Shortened: {Code} → {Url}", shortCode, req.OriginalUrl);
        return ToResponse(url, _baseUrl);
    }

    public async Task<string?> ResolveAndTrackAsync(string code)
    {
        var url = await _db.ShortenedUrls.FirstOrDefaultAsync(s =>
            (s.ShortCode == code || s.CustomAlias == code) && s.IsActive);

        if (url == null) return null;

        // Expiry check on redirect
        if (url.ExpiresAt.HasValue && url.ExpiresAt < DateTime.UtcNow)
        {
            url.IsActive = false;
            await _db.SaveChangesAsync();
            return null;
        }

        // Track click
        url.TotalClicks++;
        url.LastAccessedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return url.OriginalUrl;
    }

    public async Task<ShortenUrlResponse?> GetByCodeAsync(string code, int userId)
    {
        var url = await _db.ShortenedUrls.FirstOrDefaultAsync(s =>
            (s.ShortCode == code || s.CustomAlias == code) && s.UserId == userId);

        return url == null ? null : ToResponse(url, _baseUrl);
    }

    public async Task<List<ShortenUrlResponse>> GetMyUrlsAsync(
        int userId, int page, int pageSize)
    {
        return await _db.ShortenedUrls
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => ToResponse(s, _baseUrl))
            .ToListAsync();
    }

    public async Task<bool> UpdateAsync(int id, UpdateUrlRequest req, int userId)
    {
        var url = await _db.ShortenedUrls
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

        if (url == null) return false;

        if (req.CustomAlias != null)
        {
            if (!ShortCodeGenerator.IsValidAlias(req.CustomAlias))
                throw new ArgumentException("Invalid alias format.");

            if (await _db.ShortenedUrls.AnyAsync(s =>
                    s.CustomAlias == req.CustomAlias && s.Id != id))
                throw new InvalidOperationException("Alias already taken.");

            url.CustomAlias = req.CustomAlias;
        }

        if (req.TtlInHours.HasValue)
            url.ExpiresAt = DateTime.UtcNow.AddHours(req.TtlInHours.Value);

        if (req.IsActive.HasValue)
            url.IsActive = req.IsActive.Value;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        var url = await _db.ShortenedUrls
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

        if (url == null) return false;

        _db.ShortenedUrls.Remove(url);
        await _db.SaveChangesAsync();
        return true;
    }

    private static ShortenUrlResponse ToResponse(ShortenedUrl s, string baseUrl)
    {
        var code = s.CustomAlias ?? s.ShortCode;
        return new ShortenUrlResponse(
            s.Id, s.OriginalUrl, s.ShortCode, s.CustomAlias,
            $"{baseUrl}/r/{code}", s.TotalClicks,
            s.LastAccessedAt, s.CreatedAt, s.ExpiresAt, s.IsActive);
    }
}