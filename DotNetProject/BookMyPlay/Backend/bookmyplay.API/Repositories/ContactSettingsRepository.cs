using BookMyPlay.API.Data;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;

namespace bookmyplay.API.Repositories
{
    public class ContactSettingsRepository : RepositoryBase<ContactSettings>, IContactSettingsRepository
    {
        public ContactSettingsRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
