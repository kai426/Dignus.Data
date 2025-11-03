namespace Dignus.Data.Models.Core;

/// <summary>
/// Frozen snapshot of a question at the time a test was started
/// Preserves historical integrity - shows exactly what the candidate saw
/// </summary>
public class TestQuestionSnapshot
{
    /// <summary>
    /// Unique identifier for this snapshot
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The test instance this snapshot belongs to
    /// </summary>
    public Guid TestInstanceId { get; set; }

    /// <summary>
    /// Reference to the original question template (nullable if template deleted later)
    /// </summary>
    public Guid? QuestionTemplateId { get; set; }

    /// <summary>
    /// Version of the question template at time of snapshot
    /// </summary>
    public int QuestionTemplateVersion { get; set; }

    // Frozen question content (copied from QuestionTemplate)

    /// <summary>
    /// The question text as it appeared to the candidate
    /// </summary>
    public string QuestionText { get; set; } = null!;

    /// <summary>
    /// Multiple choice options as they appeared (JSON)
    /// </summary>
    public string? OptionsJson { get; set; }

    /// <summary>
    /// Whether multiple answers could be selected
    /// </summary>
    public bool AllowMultipleAnswers { get; set; }

    /// <summary>
    /// Max answers allowed (if multi-select)
    /// </summary>
    public int? MaxAnswersAllowed { get; set; }

    /// <summary>
    /// Display order within the test (1, 2, 3, ...)
    /// </summary>
    public int QuestionOrder { get; set; }

    /// <summary>
    /// Point value for this question
    /// </summary>
    public decimal PointValue { get; set; }

    /// <summary>
    /// Estimated time to answer (seconds)
    /// </summary>
    public int? EstimatedTimeSeconds { get; set; }

    // Frozen correct answer (for auto-grading later)

    /// <summary>
    /// Snapshot of the correct answer at test start (for objective questions)
    /// Copied from QuestionAnswer table - NEVER exposed to frontend
    /// </summary>
    public string? CorrectAnswerSnapshot { get; set; }

    /// <summary>
    /// Snapshot of grading guide (for subjective questions)
    /// </summary>
    public string? ExpectedAnswerGuideSnapshot { get; set; }

    // Navigation properties

    /// <summary>
    /// The test instance this snapshot belongs to
    /// </summary>
    public TestInstance TestInstance { get; set; } = null!;

    /// <summary>
    /// Reference to the original question template
    /// </summary>
    public QuestionTemplate? QuestionTemplate { get; set; }

    /// <summary>
    /// Video responses to this question
    /// </summary>
    public ICollection<TestVideoResponse> VideoResponses { get; set; } = new List<TestVideoResponse>();

    /// <summary>
    /// Multiple choice responses to this question
    /// </summary>
    public ICollection<TestQuestionResponse> QuestionResponses { get; set; } = new List<TestQuestionResponse>();
}
