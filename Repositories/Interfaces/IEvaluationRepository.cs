using Dignus.Data.Models;

namespace Dignus.Data.Repositories.Interfaces
{
    /// <summary>
    /// Repository interface for managing evaluation data operations.
    /// </summary>
    public interface IEvaluationRepository : IBaseRepository<Evaluation>
    {
        /// <summary>
        /// Retrieves the evaluation for a specific candidate.
        /// </summary>
        /// <param name="candidateId">The unique identifier of the candidate.</param>
        /// <returns>The evaluation for the specified candidate if found; otherwise, null.</returns>
        Task<Evaluation?> GetByCandidateIdAsync(Guid candidateId);
        
        /// <summary>
        /// Retrieves all evaluations with their associated candidate information.
        /// </summary>
        /// <returns>A collection of evaluations with candidate details.</returns>
        Task<IEnumerable<Evaluation>> GetEvaluationsWithCandidatesAsync();
    }
}