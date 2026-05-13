using Microsoft.EntityFrameworkCore;
using UrlShortener.API.Models.Entities;

namespace UrlShortener.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<ShortenedUrl> ShortenedUrls => Set<ShortenedUrl>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.HasIndex(u => u.Username).IsUnique();
            e.Property(u => u.Email).HasMaxLength(256).IsRequired();
            e.Property(u => u.Username).HasMaxLength(100).IsRequired();
            e.Property(u => u.Role).HasMaxLength(20).HasDefaultValue("User");
        });

        modelBuilder.Entity<ShortenedUrl>(e =>
        {
            e.HasIndex(s => s.ShortCode).IsUnique();
            e.HasIndex(s => s.CustomAlias).IsUnique()
             .HasFilter("[CustomAlias] IS NOT NULL");
            e.HasIndex(s => s.IsActive);
            e.HasIndex(s => s.ExpiresAt);

            e.Property(s => s.ShortCode).HasMaxLength(10).IsRequired();
            e.Property(s => s.CustomAlias).HasMaxLength(50);
            e.Property(s => s.OriginalUrl).HasMaxLength(2048).IsRequired();

            e.HasOne(s => s.User)
             .WithMany(u => u.ShortenedUrls)
             .HasForeignKey(s => s.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}