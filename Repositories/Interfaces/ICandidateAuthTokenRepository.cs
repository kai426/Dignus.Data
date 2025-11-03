using Dignus.Data.Models.Auth;

namespace Dignus.Data.Repositories.Interfaces;

public interface ICandidateAuthTokenRepository
{
    /// <summary>
    /// Create new authentication token
    /// </summary>
    Task<CandidateAuthToken> CreateTokenAsync(
        string cpf,
        string email,
        string tokenCode,
        string? ipAddress = null,
        string? userAgent = null);

    /// <summary>
    /// Get active (non-used, non-expired) token for CPF
    /// </summary>
    Task<CandidateAuthToken?> GetActiveTokenAsync(string cpf);

    /// <summary>
    /// Get latest token for CPF (regardless of status)
    /// </summary>
    Task<CandidateAuthToken?> GetLatestTokenAsync(string cpf);

    /// <summary>
    /// Invalidate all active tokens for CPF
    /// </summary>
    Task InvalidateActiveTokensAsync(string cpf);

    /// <summary>
    /// Mark token as used
    /// </summary>
    Task MarkAsUsedAsync(Guid tokenId);

    /// <summary>
    /// Increment failed attempts counter
    /// </summary>
    Task IncrementFailedAttemptsAsync(string cpf);

    /// <summary>
    /// Set lockout timestamp
    /// </summary>
    Task SetLockoutAsync(string cpf, DateTimeOffset lockoutUntil);

    /// <summary>
    /// Clear lockout and reset failed attempts
    /// </summary>
    Task ClearLockoutAsync(string cpf);

    /// <summary>
    /// Check if CPF is currently locked out
    /// </summary>
    Task<(bool IsLocked, DateTimeOffset? LockedUntil)> CheckLockoutAsync(string cpf);
}
