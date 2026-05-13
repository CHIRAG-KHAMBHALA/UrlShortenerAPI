using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrlShortener.API.Models.DTOs;
using UrlShortener.API.Services.Interfaces;

namespace UrlShortener.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UrlController : ControllerBase
{
    private readonly IUrlService _urlService;
    public UrlController(IUrlService urlService) => _urlService = urlService;

    private int UserId => int.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>Shorten a URL with optional alias and TTL</summary>
    [HttpPost("shorten")]
    public async Task<IActionResult> Shorten([FromBody] ShortenUrlRequest req)
    {
        var result = await _urlService.ShortenAsync(req, UserId);
        return CreatedAtAction(nameof(GetByCode),
            new { shortCode = result.ShortCode }, result);
    }

    /// <summary>Get link details + analytics by short code</summary>
    [HttpGet("{shortCode}")]
    public async Task<IActionResult> GetByCode(string shortCode)
    {
        var result = await _urlService.GetByCodeAsync(shortCode, UserId);
        return result == null ? NotFound() : Ok(result);
    }

    /// <summary>Get all my links — paginated</summary>
    [HttpGet("my-urls")]
    public async Task<IActionResult> GetMyUrls(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        pageSize = Math.Min(pageSize, 50);
        var data = await _urlService.GetMyUrlsAsync(UserId, page, pageSize);
        return Ok(new { page, pageSize, count = data.Count, data });
    }

    /// <summary>Update alias, TTL, or active status</summary>
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUrlRequest req)
    {
        var ok = await _urlService.UpdateAsync(id, req, UserId);
        return ok ? NoContent() : NotFound();
    }

    /// <summary>Delete a shortened link</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _urlService.DeleteAsync(id, UserId);
        return ok ? NoContent() : NotFound();
    }
}