using Dignus.Data.Models.Core;

namespace Dignus.Data.Repositories.Interfaces;

public interface ITestVideoResponseRepository
{
    Task<TestVideoResponse?> GetByIdAsync(Guid id);
    Task<List<TestVideoResponse>> GetByTestIdAsync(Guid testInstanceId);
    Task<TestVideoResponse?> GetByTestAndQuestionNumberAsync(Guid testInstanceId, int questionNumber);
    Task AddAsync(TestVideoResponse videoResponse);
    Task DeleteAsync(Guid id);
    Task SaveAsync();
}
