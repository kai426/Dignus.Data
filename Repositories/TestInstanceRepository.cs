using Dignus.Data.Models;
using Dignus.Data.Models.Core;
using Dignus.Data.Models.Enums;
using Dignus.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dignus.Data.Repositories;

public class TestInstanceRepository : ITestInstanceRepository
{
    private readonly DignusContextNew _context;

    public TestInstanceRepository(DignusContextNew context)
    {
        _context = context;
    }

    public async Task<TestInstance?> GetByIdAsync(Guid id)
    {
        return await _context.TestInstances
            .Include(t => t.Candidate)
            .Include(t => t.PortugueseReadingText)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<TestInstance?> GetByIdWithSnapshotsAsync(Guid id)
    {
        var test = await _context.TestInstances
            .FirstOrDefaultAsync(t => t.Id == id);

        if (test == null) return null;

        // Explicit loading for navigation properties
        await _context.Entry(test)
            .Collection(t => t.QuestionSnapshots)
            .LoadAsync();

        await _context.Entry(test)
            .Reference(t => t.Candidate)
            .LoadAsync();

        await _context.Entry(test)
            .Reference(t => t.PortugueseReadingText)
            .LoadAsync();

        return test;
    }

    public async Task<TestInstance?> GetByIdWithResponsesAsync(Guid id)
    {
        var test = await _context.TestInstances
            .FirstOrDefaultAsync(t => t.Id == id);

        if (test == null) return null;

        // Explicit loading for navigation properties
        await _context.Entry(test)
            .Collection(t => t.QuestionSnapshots)
            .LoadAsync();

        await _context.Entry(test)
            .Reference(t => t.Candidate)
            .LoadAsync();

        await _context.Entry(test)
            .Collection(t => t.VideoResponses)
            .LoadAsync();

        await _context.Entry(test)
            .Collection(t => t.QuestionResponses)
            .LoadAsync();

        return test;
    }

    public async Task<TestInstance?> GetByIdFullAsync(Guid id)
    {
        // Try without includes first to see if that's the issue
        var test = await _context.TestInstances
            .FirstOrDefaultAsync(t => t.Id == id);

        if (test == null) return null;

        // Load navigation properties explicitly
        await _context.Entry(test)
            .Collection(t => t.QuestionSnapshots)
            .LoadAsync();

        await _context.Entry(test)
            .Reference(t => t.Candidate)
            .LoadAsync();

        await _context.Entry(test)
            .Reference(t => t.PortugueseReadingText)
            .LoadAsync();

        await _context.Entry(test)
            .Collection(t => t.VideoResponses)
            .LoadAsync();

        await _context.Entry(test)
            .Collection(t => t.QuestionResponses)
            .LoadAsync();

        await _context.Entry(test)
            .Collection(t => t.VisualRetentionSelections)
            .LoadAsync();

        return test;
    }

    public async Task<TestInstance?> GetActiveByCandidateAndTypeAsync(Guid candidateId, TestType testType)
    {
        return await _context.TestInstances
            .Where(t => t.CandidateId == candidateId && t.TestType == testType)
            .Where(t => t.Status != TestStatus.Submitted && t.Status != TestStatus.Approved && t.Status != TestStatus.Rejected)
            .FirstOrDefaultAsync();
    }

    public async Task<List<TestInstance>> GetByCandidateIdAsync(Guid candidateId, TestType? filterByType = null)
    {
        var query = _context.TestInstances
            .Where(t => t.CandidateId == candidateId);

        if (filterByType.HasValue)
            query = query.Where(t => t.TestType == filterByType.Value);

        return await query
            .Include(t => t.PortugueseReadingText)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<TestInstance>> GetByCandidateAndTypeAsync(Guid candidateId, TestType testType)
    {
        return await _context.TestInstances
            .Where(t => t.CandidateId == candidateId && t.TestType == testType)
            .Include(t => t.PortugueseReadingText)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<TestInstance>> GetByStatusAsync(TestStatus status, TestType? filterByType = null)
    {
        var query = _context.TestInstances
            .Where(t => t.Status == status);

        if (filterByType.HasValue)
            query = query.Where(t => t.TestType == filterByType.Value);

        return await query
            .Include(t => t.Candidate)
            .OrderBy(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<TestInstance>> GetPendingGradingAsync(TestType? filterByType = null)
    {
        var query = _context.TestInstances
            .Where(t => t.Status == TestStatus.Submitted);

        if (filterByType.HasValue)
            query = query.Where(t => t.TestType == filterByType.Value);

        return await query
            .Include(t => t.Candidate)
            .Include(t => t.VideoResponses)
            .Where(t => t.VideoResponses.Any(v => v.AnalyzedAt == null))
            .OrderBy(t => t.CompletedAt)
            .ToListAsync();
    }

    public async Task<int> GetCompletedCountByCandidateAsync(Guid candidateId)
    {
        return await _context.TestInstances
            .Where(t => t.CandidateId == candidateId)
            .Where(t => t.Status == TestStatus.Submitted || t.Status == TestStatus.Approved || t.Status == TestStatus.Rejected)
            .CountAsync();
    }

    public async Task<decimal?> GetAverageScoreByTestTypeAsync(TestType testType)
    {
        return await _context.TestInstances
            .Where(t => t.TestType == testType)
            .Where(t => t.Status == TestStatus.Submitted || t.Status == TestStatus.Approved || t.Status == TestStatus.Rejected)
            .Where(t => t.Score.HasValue)
            .AverageAsync(t => t.Score);
    }

    public async Task AddAsync(TestInstance testInstance)
    {
        await _context.TestInstances.AddAsync(testInstance);
    }

    public Task UpdateAsync(TestInstance testInstance)
    {
        _context.TestInstances.Update(testInstance);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id)
    {
        var testInstance = await GetByIdAsync(id);
        if (testInstance != null)
        {
            _context.TestInstances.Remove(testInstance);
        }
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
}
