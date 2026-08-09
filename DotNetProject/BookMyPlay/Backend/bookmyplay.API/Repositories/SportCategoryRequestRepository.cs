using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BookMyPlay.API.Data;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;
using Microsoft.EntityFrameworkCore;

namespace bookmyplay.API.Repositories
{
    public class SportCategoryRequestRepository : RepositoryBase<SportCategoryRequest>, ISportCategoryRequestRepository
    {
        public SportCategoryRequestRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<SportCategoryRequest>> FindByRequestedByVendorIdOrderByCreatedAtDescAsync(long requestedByVendorId)
        {
            return await _dbSet
                .Where(s => s.RequestedByVendorId == requestedByVendorId)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<SportCategoryRequest>> FindByStatusOrderByCreatedAtDescAsync(string status)
        {
            return await _dbSet
                .Where(s => s.Status == status)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task<SportCategoryRequest?> FindBySportNameIgnoreCaseAsync(string sportName)
        {
            if (sportName == null) return null;
            return await _dbSet.FirstOrDefaultAsync(s => s.SportName.ToLower() == sportName.ToLower());
        }
    }
}
