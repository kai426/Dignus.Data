using Dignus.Data.Models.Core;

namespace Dignus.Data.Repositories.Interfaces;

public interface ITestQuestionResponseRepository
{
    Task<TestQuestionResponse?> GetByIdAsync(Guid id);
    Task<List<TestQuestionResponse>> GetByTestIdAsync(Guid testInstanceId);
    Task<TestQuestionResponse?> GetBySnapshotIdAsync(Guid questionSnapshotId);
    Task AddAsync(TestQuestionResponse response);
    Task AddRangeAsync(List<TestQuestionResponse> responses);
    Task UpdateAsync(TestQuestionResponse response);
    Task DeleteAsync(Guid id);
    Task SaveAsync();
}
