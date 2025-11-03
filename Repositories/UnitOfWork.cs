using Dignus.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace Dignus.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DignusContextNew _context;
        private IDbContextTransaction? _transaction;

        private ICandidateRepository? _candidates;
        private IRecruiterRepository? _recruiters;
        private IJobRepository? _jobs;
        private IEvaluationRepository? _evaluations;
        private ITagRepository? _tags;
        private IPortugueseReadingTextRepository? _portugueseReadingTexts;
        private ITestInstanceRepository? _testInstances;

        public UnitOfWork(DignusContextNew context)
        {
            _context = context;
        }

        public ICandidateRepository Candidates => _candidates ??= new CandidateRepository(_context);

        public IRecruiterRepository Recruiters => _recruiters ??= new RecruiterRepository(_context);

        public IJobRepository Jobs => _jobs ??= new JobRepository(_context);

        public IEvaluationRepository Evaluations =>
            _evaluations ??= new EvaluationRepository(_context);

        public ITagRepository Tags => _tags ??= new TagRepository(_context);

        public IPortugueseReadingTextRepository PortugueseReadingTexts =>
            _portugueseReadingTexts ??= new PortugueseReadingTextRepository(_context);

        public ITestInstanceRepository TestInstances =>
            _testInstances ??= new TestInstanceRepository(_context);

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}
