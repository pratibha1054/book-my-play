using System.Collections.Generic;
using System.Threading.Tasks;

namespace bookmyplay.API.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(long id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task<bool> ExistsAsync(long id);
        Task SaveChangesAsync();
    }
}
