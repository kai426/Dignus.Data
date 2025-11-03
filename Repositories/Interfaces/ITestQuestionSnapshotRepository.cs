using Dignus.Data.Models.Core;

namespace Dignus.Data.Repositories.Interfaces;

public interface ITestQuestionSnapshotRepository
{
    Task<TestQuestionSnapshot?> GetByIdAsync(Guid id);
    Task<List<TestQuestionSnapshot>> GetByTestIdAsync(Guid testInstanceId);
    Task AddAsync(TestQuestionSnapshot snapshot);
    Task AddRangeAsync(List<TestQuestionSnapshot> snapshots);
    Task SaveAsync();
}
