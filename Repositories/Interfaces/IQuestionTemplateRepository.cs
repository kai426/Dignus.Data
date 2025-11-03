using Dignus.Data.Models.Core;
using Dignus.Data.Models.Enums;

namespace Dignus.Data.Repositories.Interfaces;

public interface IQuestionTemplateRepository
{
    // Basic CRUD
    Task<QuestionTemplate?> GetByIdAsync(Guid id);
    Task<QuestionTemplate?> GetByIdWithAnswerAsync(Guid id); // Uses .IgnoreQueryFilters()
    Task AddAsync(QuestionTemplate questionTemplate);
    Task UpdateAsync(QuestionTemplate questionTemplate);
    Task UpdateRangeAsync(IEnumerable<QuestionTemplate> questionTemplates);
    Task DeactivateAsync(Guid id); // Soft delete

    // Queries
    Task<List<QuestionTemplate>> GetByTestTypeAsync(TestType testType, bool includeInactive = false);
    Task<List<QuestionTemplate>> GetByDifficultyAsync(TestType testType, string difficulty);
    Task<List<QuestionTemplate>> GetByCategoryAsync(TestType testType, string category);

    // Random selection for test creation
    Task<List<QuestionTemplate>> GetRandomQuestionsAsync(
        TestType testType,
        int count,
        string? difficulty = null,
        string[]? categories = null);

    // Admin operations (includes answers)
    Task<List<QuestionTemplate>> GetAllWithAnswersAsync(TestType testType); // ⚠️ Admin only

    // Persistence
    Task SaveAsync();
}
