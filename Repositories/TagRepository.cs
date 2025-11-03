using Dignus.Data.Models;
using Dignus.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dignus.Data.Repositories
{
    /// <summary>
    /// Repository implementation for Tag entity operations
    /// </summary>
    public class TagRepository : BaseRepository<Tag>, ITagRepository
    {
        public TagRepository(DignusContextNew context) : base(context)
        {
        }

        /// <summary>
        /// Gets a tag by its name
        /// </summary>
        /// <param name="name">The tag name</param>
        /// <returns>The tag if found, null otherwise</returns>
        public async Task<Tag?> GetByNameAsync(string name)
        {
            return await _context.Tags
                .FirstOrDefaultAsync(t => t.Name == name);
        }

        /// <summary>
        /// Gets tags assigned to a specific candidate
        /// </summary>
        /// <param name="candidateId">The candidate ID</param>
        /// <returns>Collection of tags assigned to the candidate</returns>
        public async Task<IEnumerable<Tag>> GetTagsByCandidateIdAsync(Guid candidateId)
        {
            return await _context.Candidates
                .Where(c => c.Id == candidateId)
                .SelectMany(c => c.Tags)
                .OrderBy(t => t.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Gets candidates that have a specific tag
        /// </summary>
        /// <param name="tagId">The tag ID</param>
        /// <returns>Collection of candidates with the tag</returns>
        public async Task<IEnumerable<Candidate>> GetCandidatesByTagIdAsync(Guid tagId)
        {
            return await _context.Tags
                .Where(t => t.Id == tagId)
                .SelectMany(t => t.Candidates)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
    }
}
