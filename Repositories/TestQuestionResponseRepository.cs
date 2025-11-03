using Dignus.Data.Models.Core;
using Dignus.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dignus.Data.Repositories;

public class TestQuestionResponseRepository : ITestQuestionResponseRepository
{
    private readonly DignusContextNew _context;

    public TestQuestionResponseRepository(DignusContextNew context)
    {
        _context = context;
    }

    public async Task<TestQuestionResponse?> GetByIdAsync(Guid id)
    {
        return await _context.TestQuestionResponses
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<List<TestQuestionResponse>> GetByTestIdAsync(Guid testInstanceId)
    {
        return await _context.TestQuestionResponses
            .Where(r => r.TestInstanceId == testInstanceId)
            .ToListAsync();
    }

    public async Task<TestQuestionResponse?> GetBySnapshotIdAsync(Guid questionSnapshotId)
    {
        return await _context.TestQuestionResponses
            .Where(r => r.QuestionSnapshotId == questionSnapshotId)
            .FirstOrDefaultAsync();
    }

    public async Task AddAsync(TestQuestionResponse response)
    {
        await _context.TestQuestionResponses.AddAsync(response);
    }

    public async Task AddRangeAsync(List<TestQuestionResponse> responses)
    {
        await _context.TestQuestionResponses.AddRangeAsync(responses);
    }

    public Task UpdateAsync(TestQuestionResponse response)
    {
        _context.TestQuestionResponses.Update(response);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id)
    {
        var response = await GetByIdAsync(id);
        if (response != null)
        {
            _context.TestQuestionResponses.Remove(response);
        }
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
}
