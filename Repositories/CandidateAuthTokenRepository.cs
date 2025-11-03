using Dignus.Data.Models.Auth;
using Dignus.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dignus.Data.Repositories;

public class CandidateAuthTokenRepository : ICandidateAuthTokenRepository
{
    private readonly DignusContextNew _context;
    private readonly TimeProvider _timeProvider;

    public CandidateAuthTokenRepository(
        DignusContextNew context,
        TimeProvider timeProvider)
    {
        _context = context;
        _timeProvider = timeProvider;
    }

    public async Task<CandidateAuthToken> CreateTokenAsync(
        string cpf,
        string email,
        string tokenCode,
        string? ipAddress = null,
        string? userAgent = null)
    {
        var token = new CandidateAuthToken
        {
            Id = Guid.NewGuid(),
            CPF = cpf,
            Email = email,
            TokenCode = tokenCode,
            ExpiresAt = _timeProvider.GetUtcNow().AddMinutes(15),
            IsUsed = false,
            FailedAttempts = 0,
            CreatedAt = _timeProvider.GetUtcNow(),
            IpAddress = ipAddress,
            UserAgent = userAgent
        };

        await _context.CandidateAuthTokens.AddAsync(token);
        await _context.SaveChangesAsync();

        return token;
    }

    public async Task<CandidateAuthToken?> GetActiveTokenAsync(string cpf)
    {
        var now = _timeProvider.GetUtcNow();

        return await _context.CandidateAuthTokens
            .Where(t => t.CPF == cpf &&
                       !t.IsUsed &&
                       t.ExpiresAt > now)
            .OrderByDescending(t => t.CreatedAt)
            .FirstOrDefaultAsync();
    }

    public async Task<CandidateAuthToken?> GetLatestTokenAsync(string cpf)
    {
        return await _context.CandidateAuthTokens
            .Where(t => t.CPF == cpf)
            .OrderByDescending(t => t.CreatedAt)
            .FirstOrDefaultAsync();
    }

    public async Task InvalidateActiveTokensAsync(string cpf)
    {
        var activeTokens = await _context.CandidateAuthTokens
            .Where(t => t.CPF == cpf && !t.IsUsed)
            .ToListAsync();

        foreach (var token in activeTokens)
        {
            token.IsUsed = true;
        }

        await _context.SaveChangesAsync();
    }

    public async Task MarkAsUsedAsync(Guid tokenId)
    {
        var token = await _context.CandidateAuthTokens.FindAsync(tokenId);
        if (token != null)
        {
            token.IsUsed = true;
            token.UsedAt = _timeProvider.GetUtcNow();
            await _context.SaveChangesAsync();
        }
    }

    public async Task IncrementFailedAttemptsAsync(string cpf)
    {
        var latestToken = await GetLatestTokenAsync(cpf);
        if (latestToken != null)
        {
            latestToken.FailedAttempts++;
            await _context.SaveChangesAsync();
        }
    }

    public async Task SetLockoutAsync(string cpf, DateTimeOffset lockoutUntil)
    {
        var latestToken = await GetLatestTokenAsync(cpf);
        if (latestToken != null)
        {
            latestToken.LockedUntil = lockoutUntil;
            await _context.SaveChangesAsync();
        }
    }

    public async Task ClearLockoutAsync(string cpf)
    {
        var latestToken = await GetLatestTokenAsync(cpf);
        if (latestToken != null)
        {
            latestToken.LockedUntil = null;
            latestToken.FailedAttempts = 0;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<(bool IsLocked, DateTimeOffset? LockedUntil)> CheckLockoutAsync(string cpf)
    {
        var latestToken = await GetLatestTokenAsync(cpf);

        if (latestToken == null)
            return (false, null);

        var now = _timeProvider.GetUtcNow();

        if (latestToken.LockedUntil.HasValue && latestToken.LockedUntil > now)
        {
            return (true, latestToken.LockedUntil);
        }

        // Lockout expired, clear it
        if (latestToken.LockedUntil.HasValue && latestToken.LockedUntil <= now)
        {
            await ClearLockoutAsync(cpf);
            return (false, null);
        }

        return (false, null);
    }
}
