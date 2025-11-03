using Dignus.Data.Models.Specialized;
using Dignus.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dignus.Data.Repositories
{
    public class PortugueseReadingTextRepository : BaseRepository<PortugueseReadingText>, IPortugueseReadingTextRepository
    {
        public PortugueseReadingTextRepository(DignusContextNew context) : base(context)
        {
        }

        public async Task<IEnumerable<PortugueseReadingText>> GetActiveTextsAsync()
        {
            return await _dbSet
                .Where(rt => rt.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<PortugueseReadingText>> GetActiveTextsByDifficultyAsync(string difficulty)
        {
            return await _dbSet
                .Where(rt => rt.IsActive && rt.DifficultyLevel == difficulty)
                .ToListAsync();
        }

        public async Task<PortugueseReadingText?> GetWithQuestionsAsync(Guid id)
        {
            return await _dbSet
                .FirstOrDefaultAsync(rt => rt.Id == id);
        }
    }
}
