namespace Dignus.Data.Models.Core;

/// <summary>
/// Multiple choice response for Psychology and VisualRetention tests
/// Replaces QuestionResponse table
/// </summary>
public class TestQuestionResponse
{
    /// <summary>
    /// Unique identifier for this response
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The test instance this response belongs to
    /// </summary>
    public Guid TestInstanceId { get; set; }

    /// <summary>
    /// The question snapshot this is answering
    /// </summary>
    public Guid QuestionSnapshotId { get; set; }

    /// <summary>
    /// Selected answers as JSON array: ["A"] or ["A", "C"] for multi-select
    /// </summary>
    public string SelectedAnswersJson { get; set; } = null!;

    /// <summary>
    /// Time taken to answer in milliseconds
    /// </summary>
    public int? ResponseTimeMs { get; set; }

    /// <summary>
    /// When this question was answered
    /// </summary>
    public DateTimeOffset AnsweredAt { get; set; }

    // Auto-grading (computed on submission by comparing to CorrectAnswerSnapshot)

    /// <summary>
    /// Whether the answer is correct (auto-calculated for objective questions)
    /// Null for subjective questions
    /// </summary>
    public bool? IsCorrect { get; set; }

    /// <summary>
    /// Points earned for this question
    /// </summary>
    public decimal? PointsEarned { get; set; }

    // Security

    /// <summary>
    /// The candidate who submitted this response (for IDOR protection)
    /// </summary>
    public Guid CandidateId { get; set; }

    // Navigation properties

    /// <summary>
    /// The test instance this response belongs to
    /// </summary>
    public TestInstance TestInstance { get; set; } = null!;

    /// <summary>
    /// The question snapshot this is answering
    /// </summary>
    public TestQuestionSnapshot QuestionSnapshot { get; set; } = null!;

    /// <summary>
    /// The candidate who submitted this response
    /// </summary>
    public Candidate Candidate { get; set; } = null!;
}
