using Dignus.Data.Models;
using Microsoft.EntityFrameworkCore;
using Dignus.Data.Repositories.Interfaces;

namespace Dignus.Data.Repositories
{
    public class RecruiterRepository : BaseRepository<Recruiter>, IRecruiterRepository
    {
        public RecruiterRepository(DignusContextNew context) : base(context)
        {
        }

        public async Task<Recruiter?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(r => r.Email == email);
        }
    }
}