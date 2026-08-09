using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BookMyPlay.API.Data;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;
using Microsoft.EntityFrameworkCore;

namespace bookmyplay.API.Repositories
{
    public class NotificationRepository : RepositoryBase<Notification>, INotificationRepository
    {
        public NotificationRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Notification>> FindByUserIdOrderByCreatedAtDescAsync(long userId)
        {
            return await _dbSet
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> FindByUserIdAndStatusOrderByCreatedAtDescAsync(long userId, string status)
        {
            return await _dbSet
                .Where(n => n.UserId == userId && n.Status == status)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }
    }
}
