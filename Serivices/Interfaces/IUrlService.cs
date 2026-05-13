using UrlShortener.API.Models.DTOs;

namespace UrlShortener.API.Services.Interfaces;

public interface IUrlService
{
    Task<ShortenUrlResponse> ShortenAsync(ShortenUrlRequest request, int userId);
    Task<string?> ResolveAndTrackAsync(string code);
    Task<ShortenUrlResponse?> GetByCodeAsync(string code, int userId);
    Task<List<ShortenUrlResponse>> GetMyUrlsAsync(int userId, int page, int pageSize);
    Task<bool> UpdateAsync(int id, UpdateUrlRequest request, int userId);
    Task<bool> DeleteAsync(int id, int userId);
}