using System.Threading.Tasks;
using BookMyPlay.API.Data;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;
using Microsoft.EntityFrameworkCore;

namespace bookmyplay.API.Repositories
{
    public class CategoryRepository : RepositoryBase<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Category?> FindByCategoryNameIgnoreCaseAsync(string categoryName)
        {
            if (categoryName == null) return null;
            return await _dbSet.FirstOrDefaultAsync(c => c.CategoryName != null && c.CategoryName.ToLower() == categoryName.ToLower());
        }
    }
}
