using Dignus.Data.Models.Enums;
using Dignus.Data.Models.Specialized;

namespace Dignus.Data.Models.Core;

/// <summary>
/// Represents a single test instance taken by a candidate
/// Replaces the separate PortugueseTest, MathTest, PsychologyTest, etc. tables
/// </summary>
public class TestInstance
{
    /// <summary>
    /// Unique identifier for this test instance
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Type of test (Portuguese, Math, Psychology, etc.)
    /// </summary>
    public TestType TestType { get; set; }

    /// <summary>
    /// The candidate taking this test
    /// </summary>
    public Guid CandidateId { get; set; }

    /// <summary>
    /// Current status of the test
    /// </summary>
    public TestStatus Status { get; set; } = TestStatus.NotStarted;

    /// <summary>
    /// Final score as percentage (0-100)
    /// </summary>
    public decimal? Score { get; set; }

    /// <summary>
    /// Raw score (total points earned)
    /// </summary>
    public decimal? RawScore { get; set; }

    /// <summary>
    /// Maximum possible score (total points available)
    /// </summary>
    public decimal? MaxPossibleScore { get; set; }

    /// <summary>
    /// When the candidate started the test
    /// </summary>
    public DateTimeOffset? StartedAt { get; set; }

    /// <summary>
    /// When the candidate completed/submitted the test
    /// </summary>
    public DateTimeOffset? CompletedAt { get; set; }

    /// <summary>
    /// Actual duration in seconds (CompletedAt - StartedAt)
    /// </summary>
    public int? DurationSeconds { get; set; }

    /// <summary>
    /// Time limit in seconds (if applicable)
    /// </summary>
    public int? TimeLimitSeconds { get; set; }

    /// <summary>
    /// Version of test configuration used (for tracking test logic changes)
    /// </summary>
    public int TestConfigVersion { get; set; } = 1;

    /// <summary>
    /// When this test instance was created
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// JSON metadata for test-specific fields
    /// Example for VisualRetention: {"difficultyLevel": 3, "correctMatches": 8, "totalPatterns": 10}
    /// </summary>
    public string? MetadataJson { get; set; }

    // Portuguese-specific fields
    /// <summary>
    /// For Portuguese tests: the reading text assigned
    /// </summary>
    public Guid? PortugueseReadingTextId { get; set; }

    /// <summary>
    /// For Portuguese tests: version of reading text used
    /// </summary>
    public int? PortugueseReadingTextVersion { get; set; }

    // Navigation properties

    /// <summary>
    /// The candidate who took this test
    /// </summary>
    public Candidate Candidate { get; set; } = null!;

    /// <summary>
    /// Portuguese reading text (if applicable)
    /// </summary>
    public Specialized.PortugueseReadingText? PortugueseReadingText { get; set; }

    /// <summary>
    /// Question snapshots for this test (frozen copies)
    /// </summary>
    public ICollection<TestQuestionSnapshot> QuestionSnapshots { get; set; } = new List<TestQuestionSnapshot>();

    /// <summary>
    /// Video responses for this test
    /// </summary>
    public ICollection<TestVideoResponse> VideoResponses { get; set; } = new List<TestVideoResponse>();

    /// <summary>
    /// Multiple choice responses for this test
    /// </summary>
    public ICollection<TestQuestionResponse> QuestionResponses { get; set; } = new List<TestQuestionResponse>();

    /// <summary>
    /// Visual retention selections (if VisualRetention test)
    /// </summary>
    public ICollection<VisualRetentionSelection> VisualRetentionSelections { get; set; } = new List<VisualRetentionSelection>();
}
