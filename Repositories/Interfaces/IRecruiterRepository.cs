using Dignus.Data.Models;

namespace Dignus.Data.Repositories.Interfaces
{
    /// <summary>
    /// Repository interface for managing recruiter data operations.
    /// </summary>
    public interface IRecruiterRepository : IBaseRepository<Recruiter>
    {
        /// <summary>
        /// Retrieves a recruiter by their email address.
        /// </summary>
        /// <param name="email">The email address of the recruiter.</param>
        /// <returns>The recruiter if found; otherwise, null.</returns>
        Task<Recruiter?> GetByEmailAsync(string email);
    }
}