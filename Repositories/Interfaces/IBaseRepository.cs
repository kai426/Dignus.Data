using System.Linq.Expressions;

namespace Dignus.Data.Repositories.Interfaces
{
    /// <summary>
    /// Defines the basic repository operations for a generic entity type.
    /// </summary>
    /// <typeparam name="T">The entity type that must be a reference type.</typeparam>
    public interface IBaseRepository<T> where T : class
    {
        /// <summary>
        /// Retrieves an entity by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the entity.</param>
        /// <returns>The entity if found; otherwise, null.</returns>
        Task<T?> GetByIdAsync(object id);
        
        /// <summary>
        /// Retrieves all entities from the repository.
        /// </summary>
        /// <returns>A collection of all entities.</returns>
        Task<IEnumerable<T>> GetAllAsync();
        
        /// <summary>
        /// Finds entities that match the specified predicate.
        /// </summary>
        /// <param name="predicate">The expression used to filter entities.</param>
        /// <returns>A collection of entities that match the predicate.</returns>
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        
        /// <summary>
        /// Returns the only entity that satisfies the specified predicate, or null if no such entity exists.
        /// </summary>
        /// <param name="predicate">The expression used to filter entities.</param>
        /// <returns>The single entity that matches the predicate, or null if none found.</returns>
        /// <exception cref="InvalidOperationException">Thrown when more than one entity matches the predicate.</exception>
        Task<T?> SingleOrDefaultAsync(Expression<Func<T, bool>> predicate);
        
        /// <summary>
        /// Determines whether any entity exists that matches the specified predicate.
        /// </summary>
        /// <param name="predicate">The expression used to filter entities.</param>
        /// <returns>True if any entity matches the predicate; otherwise, false.</returns>
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
        
        /// <summary>
        /// Gets the total count of entities in the repository.
        /// </summary>
        /// <returns>The total number of entities.</returns>
        Task<int> CountAsync();
        
        /// <summary>
        /// Gets the count of entities that match the specified predicate.
        /// </summary>
        /// <param name="predicate">The expression used to filter entities.</param>
        /// <returns>The number of entities that match the predicate.</returns>
        Task<int> CountAsync(Expression<Func<T, bool>> predicate);
        
        /// <summary>
        /// Adds a new entity to the repository.
        /// </summary>
        /// <param name="entity">The entity to add.</param>
        /// <returns>The added entity.</returns>
        Task<T> AddAsync(T entity);
        
        /// <summary>
        /// Adds multiple entities to the repository.
        /// </summary>
        /// <param name="entities">The collection of entities to add.</param>
        /// <returns>The collection of added entities.</returns>
        Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities);
        
        /// <summary>
        /// Updates an existing entity in the repository.
        /// </summary>
        /// <param name="entity">The entity to update.</param>
        void Update(T entity);
        
        /// <summary>
        /// Updates multiple entities in the repository.
        /// </summary>
        /// <param name="entities">The collection of entities to update.</param>
        void UpdateRange(IEnumerable<T> entities);
        
        /// <summary>
        /// Removes an entity from the repository.
        /// </summary>
        /// <param name="entity">The entity to remove.</param>
        void Remove(T entity);
        
        /// <summary>
        /// Removes multiple entities from the repository.
        /// </summary>
        /// <param name="entities">The collection of entities to remove.</param>
        void RemoveRange(IEnumerable<T> entities);
        
        /// <summary>
        /// Saves all pending changes to the underlying data store.
        /// </summary>
        /// <returns>The number of state entries written to the database.</returns>
        Task<int> SaveChangesAsync();
    }
}