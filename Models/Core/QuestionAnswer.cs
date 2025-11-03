namespace Dignus.Data.Models.Core;

/// <summary>
/// Secure answer information for questions (NEVER exposed to candidates)
/// Stored in separate table with restricted access
/// </summary>
public class QuestionAnswer
{
    /// <summary>
    /// Foreign key to the question template (1:1 relationship)
    /// </summary>
    public Guid QuestionTemplateId { get; set; }

    /// <summary>
    /// Correct answer for objective questions (e.g., "A" or "A,C" for multi-select)
    /// Null for subjective questions
    /// </summary>
    public string? CorrectAnswer { get; set; }

    /// <summary>
    /// JSON containing grading rubric/guidelines for subjective questions
    /// Example: {"key_points": ["mentions teamwork", "gives specific example"], "max_score": 5}
    /// </summary>
    public string? ExpectedAnswerGuideJson { get; set; }

    /// <summary>
    /// Markdown-formatted grading notes for human graders
    /// </summary>
    public string? GradingNotesMarkdown { get; set; }

    /// <summary>
    /// JSON array of acceptable alternative answers
    /// Example: ["B", "C"] if both are correct
    /// </summary>
    public string? AcceptableVariationsJson { get; set; }

    /// <summary>
    /// When this answer was last updated
    /// </summary>
    public DateTimeOffset UpdatedAt { get; set; }

    /// <summary>
    /// The recruiter who last updated this answer
    /// </summary>
    public Guid? UpdatedByRecruiterId { get; set; }

    // Navigation properties

    /// <summary>
    /// The question template this answer belongs to
    /// </summary>
    public QuestionTemplate QuestionTemplate { get; set; } = null!;

    /// <summary>
    /// The recruiter who last updated this answer
    /// </summary>
    public Recruiter? UpdatedBy { get; set; }
}
