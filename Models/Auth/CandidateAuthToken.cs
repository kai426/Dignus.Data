using System.ComponentModel.DataAnnotations;

namespace Dignus.Data.Models.Auth;

/// <summary>
/// Stores email verification tokens for candidate authentication
/// </summary>
public class CandidateAuthToken
{
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Candidate's CPF (11 digits, no formatting)
    /// </summary>
    [Required]
    [StringLength(11, MinimumLength = 11)]
    public string CPF { get; set; } = null!;

    /// <summary>
    /// Email address where token was sent
    /// </summary>
    [Required]
    [StringLength(255)]
    [EmailAddress]
    public string Email { get; set; } = null!;

    /// <summary>
    /// 6-digit numeric verification code
    /// </summary>
    [Required]
    [StringLength(6, MinimumLength = 6)]
    public string TokenCode { get; set; } = null!;

    /// <summary>
    /// Token expiration timestamp (15 minutes from creation)
    /// </summary>
    [Required]
    public DateTimeOffset ExpiresAt { get; set; }

    /// <summary>
    /// Whether token has been successfully used
    /// </summary>
    public bool IsUsed { get; set; }

    /// <summary>
    /// Count of failed validation attempts for this CPF
    /// </summary>
    public int FailedAttempts { get; set; }

    /// <summary>
    /// Lockout expiration timestamp (null if not locked)
    /// </summary>
    public DateTimeOffset? LockedUntil { get; set; }

    /// <summary>
    /// When token was created
    /// </summary>
    [Required]
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// When token was used (null if not used)
    /// </summary>
    public DateTimeOffset? UsedAt { get; set; }

    /// <summary>
    /// IP address of requester (for audit)
    /// </summary>
    [StringLength(45)] // IPv6 max length
    public string? IpAddress { get; set; }

    /// <summary>
    /// User agent of requester (for audit)
    /// </summary>
    [StringLength(500)]
    public string? UserAgent { get; set; }
}
