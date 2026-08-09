using System.Collections.Generic;
using System.Threading.Tasks;
using bookmyplay.API.Models;

namespace bookmyplay.API.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> FindByEmailAsync(string email);
        Task<User?> FindByPhoneAsync(string phone);
        Task<IEnumerable<User>> FindByRoleAsync(string role);
    }
}
