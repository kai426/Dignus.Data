using Dignus.Data.Models.Specialized;

namespace Dignus.Data.Repositories.Interfaces;

/// <summary>
/// Repository for Portuguese reading texts (new unified schema)
/// </summary>
public interface IPortugueseReadingTextRepositoryNew
{
    /// <summary>
    /// Get reading text by ID
    /// </summary>
    Task<PortugueseReadingText?> GetByIdAsync(Guid id);

    /// <summary>
    /// Get all active reading texts
    /// </summary>
    Task<List<PortugueseReadingText>> GetActiveTextsAsync();

    /// <summary>
    /// Get active reading texts by difficulty level
    /// </summary>
    Task<List<PortugueseReadingText>> GetByDifficultyAsync(string difficulty);

    /// <summary>
    /// Get a random reading text for test creation
    /// </summary>
    Task<PortugueseReadingText?> GetRandomTextAsync(string? difficulty = null);

    /// <summary>
    /// Add a new reading text
    /// </summary>
    Task AddAsync(PortugueseReadingText readingText);

    /// <summary>
    /// Update an existing reading text
    /// </summary>
    Task UpdateAsync(PortugueseReadingText readingText);

    /// <summary>
    /// Deactivate a reading text (soft delete)
    /// </summary>
    Task DeactivateAsync(Guid id);

    /// <summary>
    /// Save changes to the database
    /// </summary>
    Task SaveAsync();
}
