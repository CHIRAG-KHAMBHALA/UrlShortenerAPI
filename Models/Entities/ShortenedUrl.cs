namespace UrlShortener.API.Models.Entities;

public class ShortenedUrl
{
    public int Id { get; set; }
    public string OriginalUrl { get; set; } = string.Empty;

    // Ye pharmacy project se DIFFERENT hai — custom alias + auto-generated dono
    public string ShortCode { get; set; } = string.Empty;      // e.g. "abc123"
    public string? CustomAlias { get; set; }                   // e.g. "my-blog"

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAt { get; set; }        // TTL-based expiry
    public bool IsActive { get; set; } = true;

    // Analytics fields — directly on entity (denormalized for fast reads)
    public long TotalClicks { get; set; } = 0;
    public DateTime? LastAccessedAt { get; set; }

    
}