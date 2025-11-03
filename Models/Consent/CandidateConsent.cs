using System.ComponentModel.DataAnnotations;

namespace Dignus.Data.Models.Consent;

/// <summary>
/// Stores LGPD consent records for candidates
/// </summary>
public class CandidateConsent
{
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Reference to Candidate
    /// </summary>
    [Required]
    public Guid CandidateId { get; set; }

    /// <summary>
    /// Candidate's CPF (for quick lookups)
    /// </summary>
    [Required]
    [StringLength(11, MinimumLength = 11)]
    public string CPF { get; set; } = null!;

    // Privacy Policy Consent
    [Required]
    public bool AcceptedPrivacyPolicy { get; set; }

    public DateTimeOffset? PrivacyPolicyAcceptedAt { get; set; }

    [StringLength(20)]
    public string? PrivacyPolicyVersion { get; set; } // e.g., "v1.0"

    // Data Sharing Consent
    [Required]
    public bool AcceptedDataSharing { get; set; }

    public DateTimeOffset? DataSharingAcceptedAt { get; set; }

    // Credit Analysis Consent
    [Required]
    public bool AcceptedCreditAnalysis { get; set; }

    public DateTimeOffset? CreditAnalysisAcceptedAt { get; set; }

    // Audit Fields
    [StringLength(45)] // IPv6 max length
    public string? IpAddress { get; set; }

    [StringLength(500)]
    public string? UserAgent { get; set; }

    [Required]
    public DateTimeOffset CreatedAt { get; set; }

    // Navigation
    public Candidate Candidate { get; set; } = null!;
}
