using Microsoft.AspNetCore.Mvc;
using UrlShortener.API.Services.Interfaces;

namespace UrlShortener.API.Controllers;

[ApiController]
[Route("r")]
public class RedirectController : ControllerBase
{
    private readonly IUrlService _urlService;
    private readonly ILogger<RedirectController> _logger;

    public RedirectController(IUrlService urlService,
        ILogger<RedirectController> logger)
    {
        _urlService = urlService;
        _logger = logger;
    }

    /// <summary>Redirect to original URL and count click</summary>
    [HttpGet("{code}")]
    public async Task<IActionResult> RedirectToUrl(string code)  // ← naam badla
    {
        var originalUrl = await _urlService.ResolveAndTrackAsync(code);

        if (originalUrl == null)
        {
            _logger.LogWarning("Code not found or expired: {Code}", code);
            return NotFound(new { message = "Link not found or has expired." });
        }

        return Redirect(originalUrl);  // ← ye ControllerBase ka Redirect hai, theek hai
    }
}