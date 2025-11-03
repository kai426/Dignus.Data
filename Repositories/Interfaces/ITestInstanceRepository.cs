using Dignus.Data.Models;
using Dignus.Data.Models.Core;
using Dignus.Data.Models.Enums;

namespace Dignus.Data.Repositories.Interfaces;

public interface ITestInstanceRepository
{
    // Basic CRUD
    Task<TestInstance?> GetByIdAsync(Guid id);
    Task<TestInstance?> GetByIdWithSnapshotsAsync(Guid id);
    Task<TestInstance?> GetByIdWithResponsesAsync(Guid id);
    Task<TestInstance?> GetByIdFullAsync(Guid id); // All includes
    Task AddAsync(TestInstance testInstance);
    Task UpdateAsync(TestInstance testInstance);
    Task DeleteAsync(Guid id);

    // Queries
    Task<TestInstance?> GetActiveByCandidateAndTypeAsync(Guid candidateId, TestType testType);
    Task<List<TestInstance>> GetByCandidateIdAsync(Guid candidateId, TestType? filterByType = null);
    Task<List<TestInstance>> GetByCandidateAndTypeAsync(Guid candidateId, TestType testType);
    Task<List<TestInstance>> GetByStatusAsync(TestStatus status, TestType? filterByType = null);
    Task<List<TestInstance>> GetPendingGradingAsync(TestType? filterByType = null);

    // Statistics
    Task<int> GetCompletedCountByCandidateAsync(Guid candidateId);
    Task<decimal?> GetAverageScoreByTestTypeAsync(TestType testType);

    // Persistence
    Task SaveAsync();
}
