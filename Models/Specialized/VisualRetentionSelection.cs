namespace Dignus.Data.Models.Specialized;

/// <summary>
/// Records a candidate's pattern selection in a VisualRetention test
/// Tracks each individual pattern presented and the candidate's choice
/// </summary>
public class VisualRetentionSelection
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The test instance this selection belongs to
    /// </summary>
    public Guid TestInstanceId { get; set; }

    /// <summary>
    /// Sequence number of this pattern in the test (1, 2, 3, ...)
    /// </summary>
    public int PatternSequenceNumber { get; set; }

    /// <summary>
    /// The pattern the candidate selected
    /// </summary>
    public Guid? SelectedPatternId { get; set; }

    /// <summary>
    /// The correct pattern for this sequence
    /// </summary>
    public Guid CorrectPatternId { get; set; }

    /// <summary>
    /// Whether the candidate's selection was correct
    /// </summary>
    public bool IsCorrect { get; set; }

    /// <summary>
    /// Time taken to make the selection in milliseconds
    /// </summary>
    public int? ResponseTimeMs { get; set; }

    /// <summary>
    /// When the selection was made
    /// </summary>
    public DateTimeOffset AnsweredAt { get; set; }

    // Navigation properties

    /// <summary>
    /// The test instance this selection belongs to
    /// </summary>
    public Core.TestInstance TestInstance { get; set; } = null!;

    /// <summary>
    /// The pattern the candidate selected
    /// </summary>
    public VisualRetentionPattern? SelectedPattern { get; set; }

    /// <summary>
    /// The correct pattern
    /// </summary>
    public VisualRetentionPattern CorrectPattern { get; set; } = null!;
}
