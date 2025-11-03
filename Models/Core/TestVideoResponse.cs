using Dignus.Data.Models.Enums;

namespace Dignus.Data.Models.Core;

/// <summary>
/// Video response for Portuguese, Math, or Interview tests
/// Unified table replacing PortugueseVideoResponse, MathVideoResponse, InterviewVideoResponse
/// </summary>
public class TestVideoResponse
{
    /// <summary>
    /// Unique identifier for this video response
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The test instance this response belongs to
    /// </summary>
    public Guid TestInstanceId { get; set; }

    /// <summary>
    /// The question snapshot this is answering (nullable for Portuguese reading video)
    /// </summary>
    public Guid? QuestionSnapshotId { get; set; }

    /// <summary>
    /// Question number for ordering (1, 2, 3, ...) - used when QuestionSnapshotId is null
    /// </summary>
    public int QuestionNumber { get; set; }

    /// <summary>
    /// Type of response (for Portuguese: Reading or QuestionAnswer)
    /// </summary>
    public VideoResponseType? ResponseType { get; set; }

    // Video file metadata

    /// <summary>
    /// Azure Blob Storage URL for the video
    /// </summary>
    public string BlobUrl { get; set; } = null!;

    /// <summary>
    /// Container path in blob storage
    /// </summary>
    public string? BlobContainerPath { get; set; }

    /// <summary>
    /// File size in bytes
    /// </summary>
    public long FileSizeBytes { get; set; }

    /// <summary>
    /// When the video was uploaded
    /// </summary>
    public DateTimeOffset UploadedAt { get; set; }

    // Security

    /// <summary>
    /// The candidate who uploaded this video (for IDOR protection)
    /// </summary>
    public Guid CandidateId { get; set; }

    // AI Analysis (filled automatically by external AI agent)

    /// <summary>
    /// Score assigned by AI agent
    /// </summary>
    public string? Score { get; set; }

    /// <summary>
    /// Feedback from AI agent
    /// </summary>
    public string? Feedback { get; set; }

    /// <summary>
    /// Verdict from AI agent (e.g., "Approved", "Rejected", "Review Required")
    /// </summary>
    public string? Verdict { get; set; }

    /// <summary>
    /// When the AI analysis was completed
    /// </summary>
    public DateTimeOffset? AnalyzedAt { get; set; }

    // Navigation properties

    /// <summary>
    /// The test instance this response belongs to
    /// </summary>
    public TestInstance TestInstance { get; set; } = null!;

    /// <summary>
    /// The question snapshot this is answering
    /// </summary>
    public TestQuestionSnapshot? QuestionSnapshot { get; set; }

    /// <summary>
    /// The candidate who submitted this response
    /// </summary>
    public Candidate Candidate { get; set; } = null!;
}
