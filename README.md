# UrlShortener.API

Simple URL shortener API built with .NET 8.

## Features
- Create short URLs with optional custom alias
- Redirect short URLs to original links
- Click analytics (total clicks, last accessed)
- TTL-based expiry with background cleanup every 15 minutes
- IP-based rate limiting (AspNetCoreRateLimit)
- JWT authentication
- Serilog request + app logging
- Indexed lookups on `ShortCode`, `CustomAlias`, `ExpiresAt`

## Prerequisites
- .NET 8 SDK
- SQL Server or LocalDB

## Configuration
Set environment variables before running:
- `ConnectionStrings__DefaultConnection`
- `JwtSettings__SecretKey`

Optional values:
- `AppSettings__BaseUrl` (default: `https://localhost:7287`)

## Run
```bash
dotnet restore
dotnet run
```

## Endpoints
- `POST /api/url/shorten` (auth)
- `GET /api/url/{shortCode}` (auth)
- `GET /api/url/my-urls` (auth)
- `PATCH /api/url/{id}` (auth)
- `DELETE /api/url/{id}` (auth)
- `GET /r/{code}` (public redirect)

## Build
```bash
dotnet build
```
