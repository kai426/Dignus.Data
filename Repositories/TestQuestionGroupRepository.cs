using Dignus.Data.Models.Enums;
using Dignus.Data.Models.Questions;
using Dignus.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dignus.Data.Repositories;

/// <summary>
/// Repository for TestQuestionGroup data access
/// </summary>
public class TestQuestionGroupRepository : ITestQuestionGroupRepository
{
    private readonly DignusContextNew _context;

    public TestQuestionGroupRepository(DignusContextNew context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TestQuestionGroup>> GetByTestTypeAsync(TestType testType, bool activeOnly = false)
    {
        var query = _context.TestQuestionGroups
            .Where(g => g.TestType == testType);

        if (activeOnly)
        {
            query = query.Where(g => g.IsActive);
        }

        return await query
            .OrderByDescending(g => g.IsActive)
            .ThenByDescending(g => g.CreatedAt)
            .ToListAsync();
    }

    public async Task<TestQuestionGroup?> GetActiveGroupByTestTypeAsync(TestType testType)
    {
        return await _context.TestQuestionGroups
            .Where(g => g.TestType == testType && g.IsActive)
            .FirstOrDefaultAsync();
    }

    public async Task<TestQuestionGroup?> GetByIdWithQuestionsAsync(Guid id)
    {
        return await _context.TestQuestionGroups
            .Include(g => g.Questions.OrderBy(q => q.GroupOrder))
            .Where(g => g.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<TestQuestionGroup?> GetByIdAsync(Guid id)
    {
        return await _context.TestQuestionGroups
            .FindAsync(id);
    }

    public async Task<TestQuestionGroup> CreateAsync(TestQuestionGroup group)
    {
        _context.TestQuestionGroups.Add(group);
        await _context.SaveChangesAsync();
        return group;
    }

    public async Task<TestQuestionGroup> UpdateAsync(TestQuestionGroup group)
    {
        _context.TestQuestionGroups.Update(group);
        await _context.SaveChangesAsync();
        return group;
    }

    public async Task DeleteAsync(Guid id)
    {
        var group = await GetByIdAsync(id);
        if (group != null)
        {
            _context.TestQuestionGroups.Remove(group);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> HasActiveGroupAsync(TestType testType)
    {
        return await _context.TestQuestionGroups
            .AnyAsync(g => g.TestType == testType && g.IsActive);
    }

    public async Task DeactivateAllGroupsForTestTypeAsync(TestType testType)
    {
        var groups = await _context.TestQuestionGroups
            .Where(g => g.TestType == testType && g.IsActive)
            .ToListAsync();

        foreach (var group in groups)
        {
            group.IsActive = false;
            group.UpdatedAt = DateTimeOffset.UtcNow;
        }

        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<TestQuestionGroup>> GetAllAsync()
    {
        return await _context.TestQuestionGroups
            .Include(g => g.Questions)
            .OrderByDescending(g => g.IsActive)
            .ThenByDescending(g => g.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> IsGroupUsedInTestsAsync(Guid groupId)
    {
        // Check if any TestQuestionSnapshot references questions from this group
        return await _context.TestQuestionSnapshots
            .AnyAsync(s => s.QuestionTemplate != null &&
                          s.QuestionTemplate.TestQuestionGroupId == groupId);
    }
}
