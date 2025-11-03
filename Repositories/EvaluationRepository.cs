using Dignus.Data.Models;
using Microsoft.EntityFrameworkCore;
using Dignus.Data.Repositories.Interfaces;

namespace Dignus.Data.Repositories
{
    public class EvaluationRepository : BaseRepository<Evaluation>, IEvaluationRepository
    {
        public EvaluationRepository(DignusContextNew context) : base(context)
        {
        }

        public async Task<Evaluation?> GetByCandidateIdAsync(Guid candidateId)
        {
            return await _dbSet.FirstOrDefaultAsync(e => e.Candidate.Id == candidateId);
        }

        public async Task<IEnumerable<Evaluation>> GetEvaluationsWithCandidatesAsync()
        {
            return await _dbSet
                .Include(e => e.Candidate)
                .ToListAsync();
        }
    }
}