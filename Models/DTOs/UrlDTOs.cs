namespace UrlShortener.API.Models.DTOs;

public record ShortenUrlRequest(
    string OriginalUrl,
    string? CustomAlias,
    int? TtlInHours
);

public record ShortenUrlResponse(
    int Id,
    string OriginalUrl,
    string ShortCode,
    string? CustomAlias,
    string ShortUrl,
    long TotalClicks,
    DateTime? LastAccessedAt,
    DateTime CreatedAt,
    DateTime? ExpiresAt,
    bool IsActive
);

public record UpdateUrlRequest(
    string? CustomAlias,
    int? TtlInHours,
    bool? IsActive
);