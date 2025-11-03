namespace Dignus.Data.Repositories.Interfaces
{
    /// <summary>
    /// Defines a unit of work pattern that coordinates multiple repository operations within a single transaction.
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Gets the repository for candidate operations.
        /// </summary>
        ICandidateRepository Candidates { get; }

        /// <summary>
        /// Gets the repository for recruiter operations.
        /// </summary>
        IRecruiterRepository Recruiters { get; }

        /// <summary>
        /// Gets the repository for job operations.
        /// </summary>
        IJobRepository Jobs { get; }

        /// <summary>
        /// Gets the repository for evaluation operations.
        /// </summary>
        IEvaluationRepository Evaluations { get; }

        /// <summary>
        /// Gets the repository for tag operations.
        /// </summary>
        ITagRepository Tags { get; }

        /// <summary>
        /// Gets the repository for Portuguese reading text operations.
        /// </summary>
        IPortugueseReadingTextRepository PortugueseReadingTexts { get; }

        /// <summary>
        /// Gets the repository for test instance operations (new unified test system).
        /// </summary>
        ITestInstanceRepository TestInstances { get; }

        /// <summary>
        /// Saves all pending changes across all repositories to the underlying data store.
        /// </summary>
        /// <returns>The number of state entries written to the database.</returns>
        Task<int> SaveChangesAsync();

        /// <summary>
        /// Begins a new database transaction.
        /// </summary>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task BeginTransactionAsync();

        /// <summary>
        /// Commits the current database transaction.
        /// </summary>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task CommitTransactionAsync();

        /// <summary>
        /// Rolls back the current database transaction.
        /// </summary>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task RollbackTransactionAsync();
    }
}
