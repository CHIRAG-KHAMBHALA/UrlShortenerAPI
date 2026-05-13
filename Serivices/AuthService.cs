using Microsoft.EntityFrameworkCore;
using UrlShortener.API.Data;
using UrlShortener.API.Helpers;
using UrlShortener.API.Models.DTOs;
using UrlShortener.API.Models.Entities;
using UrlShortener.API.Services.Interfaces;

namespace UrlShortener.API.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly JwtHelper _jwt;
    private readonly ILogger<AuthService> _logger;

    public AuthService(AppDbContext db, JwtHelper jwt, ILogger<AuthService> logger)
    {
        _db = db; _jwt = jwt; _logger = logger;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest req)
    {
        if (await _db.Users.AnyAsync(u => u.Email == req.Email))
            throw new InvalidOperationException("Email already registered.");

        if (await _db.Users.AnyAsync(u => u.Username == req.Username))
            throw new InvalidOperationException("Username already taken.");

        var user = new User
        {
            Username = req.Username,
            Email = req.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password)
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        _logger.LogInformation("User registered: {Email}", user.Email);

        var (token, expiresAt) = _jwt.GenerateToken(user);
        return new AuthResponse(token, user.Username, user.Email, expiresAt);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest req)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email == req.Email && u.IsActive);

        if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        _logger.LogInformation("User logged in: {Email}", user.Email);

        var (token, expiresAt) = _jwt.GenerateToken(user);
        return new AuthResponse(token, user.Username, user.Email, expiresAt);
    }
}