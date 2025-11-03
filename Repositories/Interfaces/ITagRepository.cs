using Dignus.Data.Models;

namespace Dignus.Data.Repositories.Interfaces
{
    /// <summary>
    /// Repository interface for Tag entity operations
    /// </summary>
    public interface ITagRepository : IBaseRepository<Tag>
    {
        /// <summary>
        /// Gets a tag by its name
        /// </summary>
        /// <param name="name">The tag name</param>
        /// <returns>The tag if found, null otherwise</returns>
        Task<Tag?> GetByNameAsync(string name);
        
        /// <summary>
        /// Gets tags assigned to a specific candidate
        /// </summary>
        /// <param name="candidateId">The candidate ID</param>
        /// <returns>Collection of tags assigned to the candidate</returns>
        Task<IEnumerable<Tag>> GetTagsByCandidateIdAsync(Guid candidateId);
        
        /// <summary>
        /// Gets candidates that have a specific tag
        /// </summary>
        /// <param name="tagId">The tag ID</param>
        /// <returns>Collection of candidates with the tag</returns>
        Task<IEnumerable<Candidate>> GetCandidatesByTagIdAsync(Guid tagId);
    }
}
