namespace Dignus.Data.Models.Specialized;

/// <summary>
/// Visual pattern used in VisualRetention tests
/// Reusable patterns for memory/pattern recognition testing
/// </summary>
public class VisualRetentionPattern
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// URL to the pattern image in storage
    /// </summary>
    public string PatternImageUrl { get; set; } = null!;

    /// <summary>
    /// Difficulty level (1-5)
    /// </summary>
    public int DifficultyLevel { get; set; }

    /// <summary>
    /// Order in the sequence if part of a set
    /// </summary>
    public int SequenceOrder { get; set; }

    /// <summary>
    /// How long the pattern is shown in milliseconds
    /// </summary>
    public int DurationMs { get; set; }

    /// <summary>
    /// Whether this pattern is active
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// When this pattern was created
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }

    // Navigation properties

    /// <summary>
    /// Selections where this was the correct answer
    /// </summary>
    public ICollection<VisualRetentionSelection> CorrectSelections { get; set; } = new List<VisualRetentionSelection>();

    /// <summary>
    /// Selections where this was the candidate's choice
    /// </summary>
    public ICollection<VisualRetentionSelection> CandidateSelections { get; set; } = new List<VisualRetentionSelection>();
}
