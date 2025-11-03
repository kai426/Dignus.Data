using Dignus.Data.Models.Core;
using Dignus.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dignus.Data.Repositories;

public class TestVideoResponseRepository : ITestVideoResponseRepository
{
    private readonly DignusContextNew _context;

    public TestVideoResponseRepository(DignusContextNew context)
    {
        _context = context;
    }

    public async Task<TestVideoResponse?> GetByIdAsync(Guid id)
    {
        return await _context.TestVideoResponses
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<List<TestVideoResponse>> GetByTestIdAsync(Guid testInstanceId)
    {
        return await _context.TestVideoResponses
            .Where(v => v.TestInstanceId == testInstanceId)
            .OrderBy(v => v.QuestionNumber)
            .ToListAsync();
    }

    public async Task<TestVideoResponse?> GetByTestAndQuestionNumberAsync(Guid testInstanceId, int questionNumber)
    {
        return await _context.TestVideoResponses
            .Where(v => v.TestInstanceId == testInstanceId && v.QuestionNumber == questionNumber)
            .FirstOrDefaultAsync();
    }

    public async Task AddAsync(TestVideoResponse videoResponse)
    {
        await _context.TestVideoResponses.AddAsync(videoResponse);
    }

    public async Task DeleteAsync(Guid id)
    {
        var videoResponse = await GetByIdAsync(id);
        if (videoResponse != null)
        {
            _context.TestVideoResponses.Remove(videoResponse);
        }
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
}
