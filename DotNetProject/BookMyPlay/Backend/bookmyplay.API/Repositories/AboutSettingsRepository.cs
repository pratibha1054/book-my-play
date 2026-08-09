using BookMyPlay.API.Data;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;

namespace bookmyplay.API.Repositories
{
    public class AboutSettingsRepository : RepositoryBase<AboutSettings>, IAboutSettingsRepository
    {
        public AboutSettingsRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
