using Dignus.Data.Models;

namespace Dignus.Data.Repositories.Interfaces
{
    public interface IJobRepository : IBaseRepository<Job>
    {
        Task<Job?> GetByIdAsync(Guid id);
    }
}
