using System.Net;
using System.Text.Json;

namespace UrlShortener.API.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        try
        {
            await _next(ctx);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled: {Msg}", ex.Message);

            var (code, msg) = ex switch
            {
                ArgumentException e => (400, e.Message),
                InvalidOperationException e => (409, e.Message),
                UnauthorizedAccessException e => (401, e.Message),
                KeyNotFoundException e => (404, e.Message),
                _ => (500, "An unexpected error occurred.")
            };

            ctx.Response.StatusCode = code;
            ctx.Response.ContentType = "application/json";

            await ctx.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                statusCode = code,
                message = msg,
                timestamp = DateTime.UtcNow
            }));
        }
    }
}