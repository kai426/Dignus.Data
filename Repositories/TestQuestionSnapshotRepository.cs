using Dignus.Data.Models.Core;
using Dignus.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dignus.Data.Repositories;

public class TestQuestionSnapshotRepository : ITestQuestionSnapshotRepository
{
    private readonly DignusContextNew _context;

    public TestQuestionSnapshotRepository(DignusContextNew context)
    {
        _context = context;
    }

    public async Task<TestQuestionSnapshot?> GetByIdAsync(Guid id)
    {
        return await _context.TestQuestionSnapshots
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<List<TestQuestionSnapshot>> GetByTestIdAsync(Guid testInstanceId)
    {
        return await _context.TestQuestionSnapshots
            .Where(s => s.TestInstanceId == testInstanceId)
            .OrderBy(s => s.QuestionOrder)
            .ToListAsync();
    }

    public async Task AddAsync(TestQuestionSnapshot snapshot)
    {
        await _context.TestQuestionSnapshots.AddAsync(snapshot);
    }

    public async Task AddRangeAsync(List<TestQuestionSnapshot> snapshots)
    {
        await _context.TestQuestionSnapshots.AddRangeAsync(snapshots);
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
}
