using System.Threading.Tasks;
using bookmyplay.API.Models;

namespace bookmyplay.API.Interfaces
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<Category?> FindByCategoryNameIgnoreCaseAsync(string categoryName);
    }
}
