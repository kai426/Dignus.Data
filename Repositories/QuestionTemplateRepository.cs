using Dignus.Data.Models.Core;
using Dignus.Data.Models.Enums;
using Dignus.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dignus.Data.Repositories;

public class QuestionTemplateRepository : IQuestionTemplateRepository
{
    private readonly DignusContextNew _context;

    public QuestionTemplateRepository(DignusContextNew context)
    {
        _context = context;
    }

    public async Task<QuestionTemplate?> GetByIdAsync(Guid id)
    {
        return await _context.QuestionTemplates
            .FirstOrDefaultAsync(qt => qt.Id == id);
    }

    public async Task<QuestionTemplate?> GetByIdWithAnswerAsync(Guid id)
    {
        // ⚠️ SECURITY: Use .IgnoreQueryFilters() to access QuestionAnswer
        return await _context.QuestionTemplates
            .Include(qt => qt.Answer)
            .IgnoreQueryFilters() // Required to bypass global filter
            .FirstOrDefaultAsync(qt => qt.Id == id);
    }

    public async Task<List<QuestionTemplate>> GetByTestTypeAsync(TestType testType, bool includeInactive = false)
    {
        var query = _context.QuestionTemplates
            .Where(qt => qt.TestType == testType);

        if (!includeInactive)
            query = query.Where(qt => qt.IsActive);

        return await query
            .OrderBy(qt => qt.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<QuestionTemplate>> GetByDifficultyAsync(TestType testType, string difficulty)
    {
        return await _context.QuestionTemplates
            .Where(qt => qt.TestType == testType && qt.IsActive)
            .Where(qt => qt.DifficultyLevel == difficulty)
            .ToListAsync();
    }

    public async Task<List<QuestionTemplate>> GetByCategoryAsync(TestType testType, string category)
    {
        return await _context.QuestionTemplates
            .Where(qt => qt.TestType == testType && qt.IsActive)
            .Where(qt => qt.CategoryTags != null && qt.CategoryTags.Contains(category))
            .ToListAsync();
    }

    public async Task<List<QuestionTemplate>> GetRandomQuestionsAsync(
        TestType testType,
        int count,
        string? difficulty = null,
        string[]? categories = null)
    {
        var query = _context.QuestionTemplates
            .Include(qt => qt.Answer)
            .IgnoreQueryFilters() // Need answers for snapshotting
            .Where(qt => qt.TestType == testType && qt.IsActive);

        if (!string.IsNullOrEmpty(difficulty))
            query = query.Where(qt => qt.DifficultyLevel == difficulty);

        if (categories != null && categories.Any())
            query = query.Where(qt => qt.CategoryTags != null && qt.CategoryTags.Any(tag => categories.Contains(tag)));

        // Random selection using GUID ordering (simple but not perfectly random)
        return await query
            .OrderBy(qt => Guid.NewGuid())
            .Take(count)
            .ToListAsync();
    }

    public async Task<List<QuestionTemplate>> GetAllWithAnswersAsync(TestType testType)
    {
        // ⚠️ ADMIN ONLY - includes correct answers
        return await _context.QuestionTemplates
            .Include(qt => qt.Answer)
            .IgnoreQueryFilters()
            .Where(qt => qt.TestType == testType)
            .ToListAsync();
    }

    public async Task AddAsync(QuestionTemplate questionTemplate)
    {
        await _context.QuestionTemplates.AddAsync(questionTemplate);
    }

    public Task UpdateAsync(QuestionTemplate questionTemplate)
    {
        questionTemplate.UpdatedAt = DateTimeOffset.UtcNow;
        questionTemplate.Version++; // Increment version
        _context.QuestionTemplates.Update(questionTemplate);
        return Task.CompletedTask;
    }

    public Task UpdateRangeAsync(IEnumerable<QuestionTemplate> questionTemplates)
    {
        foreach (var template in questionTemplates)
        {
            template.UpdatedAt = DateTimeOffset.UtcNow;
        }
        _context.QuestionTemplates.UpdateRange(questionTemplates);
        return Task.CompletedTask;
    }

    public async Task DeactivateAsync(Guid id)
    {
        var question = await GetByIdAsync(id);
        if (question != null)
        {
            question.IsActive = false;
            question.UpdatedAt = DateTimeOffset.UtcNow;
            _context.QuestionTemplates.Update(question);
        }
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
}
