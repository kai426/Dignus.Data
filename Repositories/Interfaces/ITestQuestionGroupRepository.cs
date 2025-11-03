using Dignus.Data.Models.Enums;
using Dignus.Data.Models.Questions;

namespace Dignus.Data.Repositories.Interfaces;

/// <summary>
/// Repository interface for TestQuestionGroup data access
/// </summary>
public interface ITestQuestionGroupRepository
{
    /// <summary>
    /// Get all question groups for a specific test type
    /// </summary>
    Task<IEnumerable<TestQuestionGroup>> GetByTestTypeAsync(TestType testType, bool activeOnly = false);

    /// <summary>
    /// Get the active question group for a test type
    /// Only one active group per test type is allowed
    /// </summary>
    Task<TestQuestionGroup?> GetActiveGroupByTestTypeAsync(TestType testType);

    /// <summary>
    /// Get a question group by ID, including all questions ordered by GroupOrder
    /// </summary>
    Task<TestQuestionGroup?> GetByIdWithQuestionsAsync(Guid id);

    /// <summary>
    /// Get a question group by ID
    /// </summary>
    Task<TestQuestionGroup?> GetByIdAsync(Guid id);

    /// <summary>
    /// Create a new question group
    /// </summary>
    Task<TestQuestionGroup> CreateAsync(TestQuestionGroup group);

    /// <summary>
    /// Update an existing question group
    /// </summary>
    Task<TestQuestionGroup> UpdateAsync(TestQuestionGroup group);

    /// <summary>
    /// Delete a question group
    /// </summary>
    Task DeleteAsync(Guid id);

    /// <summary>
    /// Check if a test type already has an active group
    /// </summary>
    Task<bool> HasActiveGroupAsync(TestType testType);

    /// <summary>
    /// Deactivate all groups for a test type
    /// Used before activating a new group to ensure only one is active
    /// </summary>
    Task DeactivateAllGroupsForTestTypeAsync(TestType testType);

    /// <summary>
    /// Save changes to the database
    /// </summary>
    Task SaveChangesAsync();

    /// <summary>
    /// Get all question groups
    /// </summary>
    Task<IEnumerable<TestQuestionGroup>> GetAllAsync();

    /// <summary>
    /// Check if a question group is used in any tests
    /// </summary>
    Task<bool> IsGroupUsedInTestsAsync(Guid groupId);
}
