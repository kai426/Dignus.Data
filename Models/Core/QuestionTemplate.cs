using Dignus.Data.Models.Enums;

namespace Dignus.Data.Models.Core;

/// <summary>
/// Master question template (question bank) - reusable across multiple test instances
/// </summary>
public class QuestionTemplate
{
    /// <summary>
    /// Unique identifier for the question template
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Type of test this question belongs to
    /// </summary>
    public TestType TestType { get; set; }

    /// <summary>
    /// The question text displayed to candidates
    /// </summary>
    public string QuestionText { get; set; } = null!;

    /// <summary>
    /// JSON string containing multiple choice options: {"A": "Option 1", "B": "Option 2", ...}
    /// Null for non-multiple-choice questions (video responses)
    /// </summary>
    public string? OptionsJson { get; set; }

    /// <summary>
    /// Whether multiple answers can be selected (for multiple choice questions)
    /// </summary>
    public bool AllowMultipleAnswers { get; set; }

    /// <summary>
    /// Maximum number of answers that can be selected (for multi-select questions)
    /// Null means no limit or not applicable
    /// </summary>
    public int? MaxAnswersAllowed { get; set; }

    /// <summary>
    /// Difficulty level: easy, medium, hard
    /// </summary>
    public string DifficultyLevel { get; set; } = "medium";

    /// <summary>
    /// Category tags for classification (e.g., ['algebra', 'word-problem'])
    /// Stored as PostgreSQL array
    /// </summary>
    public string[]? CategoryTags { get; set; }

    /// <summary>
    /// Estimated time in seconds to answer this question
    /// </summary>
    public int? EstimatedTimeSeconds { get; set; }

    /// <summary>
    /// Point value for this question (used in scoring)
    /// </summary>
    public decimal PointValue { get; set; } = 1.00m;

    /// <summary>
    /// Whether this question is active and can be used in new tests
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Version number for tracking question changes
    /// </summary>
    public int Version { get; set; } = 1;

    /// <summary>
    /// When this question template was created
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// When this question template was last updated
    /// </summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>
    /// The recruiter who created this question
    /// </summary>
    public Guid? CreatedByRecruiterId { get; set; }

    /// <summary>
    /// Optional group this question belongs to (for grouped questions like Portuguese)
    /// Null for standalone questions
    /// </summary>
    public Guid? TestQuestionGroupId { get; set; }

    /// <summary>
    /// Order within the group (1, 2, 3 for Portuguese questions)
    /// Null for questions not in a group
    /// </summary>
    public int? GroupOrder { get; set; }

    // Navigation properties

    /// <summary>
    /// The recruiter who created this question
    /// </summary>
    public Recruiter? CreatedBy { get; set; }

    /// <summary>
    /// Secure answer information for this question (separate table for security)
    /// </summary>
    public QuestionAnswer? Answer { get; set; }

    /// <summary>
    /// Test question snapshots that were created from this template
    /// </summary>
    public ICollection<TestQuestionSnapshot> Snapshots { get; set; } = new List<TestQuestionSnapshot>();

    /// <summary>
    /// The question group this question belongs to (for grouped questions)
    /// </summary>
    public Questions.TestQuestionGroup? QuestionGroup { get; set; }
}
