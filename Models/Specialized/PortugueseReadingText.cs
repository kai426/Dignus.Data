namespace Dignus.Data.Models.Specialized;

/// <summary>
/// Reading passage for Portuguese comprehension tests
/// Reusable across multiple test instances
/// </summary>
public class PortugueseReadingText
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Title of the reading passage
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// The full text content
    /// </summary>
    public string Content { get; set; } = null!;

    /// <summary>
    /// Author name (if applicable)
    /// </summary>
    public string? AuthorName { get; set; }

    /// <summary>
    /// Source attribution/citation
    /// </summary>
    public string? SourceAttribution { get; set; }

    /// <summary>
    /// Difficulty level: easy, medium, hard
    /// </summary>
    public string DifficultyLevel { get; set; } = "medium";

    /// <summary>
    /// Estimated reading time in minutes
    /// </summary>
    public int EstimatedReadingTimeMinutes { get; set; } = 3;

    /// <summary>
    /// Word count of the passage
    /// </summary>
    public int? WordCount { get; set; }

    /// <summary>
    /// Whether this text is active and can be used in new tests
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Version number for tracking changes
    /// </summary>
    public int Version { get; set; } = 1;

    /// <summary>
    /// When this text was created
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// When this text was last updated
    /// </summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    // Navigation properties

    /// <summary>
    /// Test instances using this reading text
    /// </summary>
    public ICollection<Core.TestInstance> TestInstances { get; set; } = new List<Core.TestInstance>();
}
