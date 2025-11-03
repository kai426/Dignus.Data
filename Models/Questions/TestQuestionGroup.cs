using System.ComponentModel.DataAnnotations;
using Dignus.Data.Models.Core;
using Dignus.Data.Models.Enums;

namespace Dignus.Data.Models.Questions;

/// <summary>
/// Groups related questions for a specific test type
/// Example: Portuguese group with 3 comprehension questions
/// </summary>
public class TestQuestionGroup
{
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Test type this group belongs to
    /// </summary>
    [Required]
    public TestType TestType { get; set; }

    /// <summary>
    /// Human-readable name for admin portal
    /// Example: "Portuguese: Default Questions"
    /// </summary>
    [Required]
    [StringLength(200)]
    public string GroupName { get; set; } = null!;

    /// <summary>
    /// Optional description
    /// </summary>
    [StringLength(1000)]
    public string? Description { get; set; }

    /// <summary>
    /// Difficulty level (for future filtering)
    /// </summary>
    [StringLength(20)]
    public string? DifficultyLevel { get; set; }

    /// <summary>
    /// Whether this group is active and can be used for new tests
    /// Only ONE active group per test type allowed
    /// </summary>
    [Required]
    public bool IsActive { get; set; }

    /// <summary>
    /// Creation timestamp
    /// </summary>
    [Required]
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// Last modification timestamp
    /// </summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>
    /// Admin who created this group
    /// </summary>
    public Guid? CreatedByRecruiterId { get; set; }

    // Navigation Properties
    public ICollection<QuestionTemplate> Questions { get; set; } = new List<QuestionTemplate>();
}
