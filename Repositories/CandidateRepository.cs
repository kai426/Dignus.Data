using Dignus.Data.Models;
using Dignus.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dignus.Data.Repositories
{
    public class CandidateRepository : BaseRepository<Candidate>, ICandidateRepository
    {
        public CandidateRepository(DignusContextNew context)
            : base(context) { }

        public async Task<Candidate?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.Email == email);
        }

        public async Task<Candidate?> GetByCpfAsync(string cpf)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.Cpf == cpf);
        }

        public async Task<Candidate?> GetWithTestsAsync(Guid id)
        {
            // Note: Old test navigation properties removed
            // Use TestInstanceRepository to get tests for a candidate
            return await _dbSet
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Candidate?> GetWithEvaluationAsync(Guid id)
        {
            return await _dbSet.Include(c => c.Evaluation).FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Candidate>> GetByJobAsync(Guid jobId)
        {
            return await _dbSet.Where(c => c.Job.Id == jobId).ToListAsync();
        }

        public async Task<IEnumerable<Candidate>> GetPaginatedAsync(int skip, int take)
        {
            if (skip < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(skip),
                    skip,
                    "Parameter 'skip' must be greater than or equal to 0."
                );
            if (take <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(take),
                    take,
                    "Parameter 'take' must be greater than 0."
                );

            return await _dbSet.OrderBy(c => c.CreatedAt).Skip(skip).Take(take).ToListAsync();
        }

        public async Task<IEnumerable<Candidate>> GetOrderedPaginatedAsync(int skip, int take)
        {
            if (skip < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(skip),
                    skip,
                    "Parameter 'skip' must be >= 0."
                );
            if (take <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(take),
                    take,
                    "Parameter 'take' must be > 0."
                );

            return await _dbSet
                .AsNoTracking()
                .Include(c => c.Job)
                .Include(c => c.Recruiter)
                .Include(c => c.Evaluation)
                .Include(c => c.Tags)
                .OrderBy(c =>
                    c.Status == CandidateStatus.Approved ? 0
                    : c.Status == CandidateStatus.InProcess ? 1
                    : 2
                )
                .ThenBy(c => c.Name)
                .Skip(skip)
                .Take(take)
                .ToListAsync();
        }

        public IQueryable<Candidate> Query()
        {
            return _context
                .Set<Candidate>()
                .Include(c => c.Job)
                .Include(c => c.Recruiter)
                .Include(c => c.Evaluation)
                .Include(c => c.Tags);
        }
    }
}
