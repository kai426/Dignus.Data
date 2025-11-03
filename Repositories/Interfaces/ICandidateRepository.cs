using Dignus.Data.Models;

namespace Dignus.Data.Repositories.Interfaces
{
    /// <summary>
    /// Repository interface for managing candidate data operations.
    /// </summary>
    public interface ICandidateRepository : IBaseRepository<Candidate>
    {
        /// <summary>
        /// Retrieves a candidate by their email address.
        /// </summary>
        /// <param name="email">The email address of the candidate.</param>
        /// <returns>The candidate if found; otherwise, null.</returns>
        Task<Candidate?> GetByEmailAsync(string email);

        /// <summary>
        /// Retrieves a candidate by their CPF (Brazilian tax ID).
        /// </summary>
        /// <param name="cpf">The CPF of the candidate.</param>
        /// <returns>The candidate if found; otherwise, null.</returns>
        Task<Candidate?> GetByCpfAsync(string cpf);

        /// <summary>
        /// Retrieves a candidate with their associated test data.
        /// </summary>
        /// <param name="id">The unique identifier of the candidate.</param>
        /// <returns>The candidate with test information if found; otherwise, null.</returns>
        Task<Candidate?> GetWithTestsAsync(Guid id);

        /// <summary>
        /// Retrieves a candidate with their associated evaluation data.
        /// </summary>
        /// <param name="id">The unique identifier of the candidate.</param>
        /// <returns>The candidate with evaluation information if found; otherwise, null.</returns>
        Task<Candidate?> GetWithEvaluationAsync(Guid id);

        /// <summary>
        /// Retrieves all candidates associated with a specific job.
        /// </summary>
        /// <param name="jobId">The unique identifier of the job.</param>
        /// <returns>A collection of candidates for the specified job.</returns>
        Task<IEnumerable<Candidate>> GetByJobAsync(Guid jobId);

        /// <summary>
        /// Retrieves a paginated list of candidates.
        /// </summary>
        /// <param name="skip">The number of records to skip.</param>
        /// <param name="take">The number of records to take.</param>
        /// <returns>A paginated list of candidates.</returns>
        Task<IEnumerable<Candidate>> GetPaginatedAsync(int skip, int take);

        Task<IEnumerable<Candidate>> GetOrderedPaginatedAsync(int skip, int take);

        IQueryable<Candidate> Query();
    }
}
