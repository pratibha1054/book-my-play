using System.Collections.Generic;
using System.Threading.Tasks;
using bookmyplay.API.Models;

namespace bookmyplay.API.Interfaces
{
    public interface INotificationRepository : IRepository<Notification>
    {
        Task<IEnumerable<Notification>> FindByUserIdOrderByCreatedAtDescAsync(long userId);
        Task<IEnumerable<Notification>> FindByUserIdAndStatusOrderByCreatedAtDescAsync(long userId, string status);
    }
}
