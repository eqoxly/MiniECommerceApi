using System.Linq.Expressions;

namespace MiniECommerceApi.Repositories.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();
        Task<T?> GetByIdAsync(Guid id);
        Task<List<T>> WhereAsync(Expression<Func<T, bool>> predicate);
        Task AddAsync(T entity);
        Task Update(T entity);
        void Remove(T entity);
        Task<int> SaveChangesAsync();
    }
}
