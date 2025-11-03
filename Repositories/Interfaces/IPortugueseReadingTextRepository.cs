using Dignus.Data.Models.Specialized;

namespace Dignus.Data.Repositories.Interfaces
{
    public interface IPortugueseReadingTextRepository : IBaseRepository<PortugueseReadingText>
    {
        Task<IEnumerable<PortugueseReadingText>> GetActiveTextsAsync();
        Task<IEnumerable<PortugueseReadingText>> GetActiveTextsByDifficultyAsync(string difficulty);
        Task<PortugueseReadingText?> GetWithQuestionsAsync(Guid id);
    }
}
