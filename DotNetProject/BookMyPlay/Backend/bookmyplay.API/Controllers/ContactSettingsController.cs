using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;

namespace bookmyplay.API.Controllers
{
    [ApiController]
    [Route("api/contact-settings")]
    public class ContactSettingsController : ControllerBase
    {
        private readonly IContactSettingsRepository _repository;

        public ContactSettingsController(IContactSettingsRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetSettings()
        {
            var list = await _repository.GetAllAsync();
            var settings = list.FirstOrDefault();
            if (settings == null)
            {
                settings = new ContactSettings
                {
                    CompanyName = "BookMyPlay Ltd.",
                    Phone = "+1 (555) 019-9000",
                    Email = "info@bookmyplay.com",
                    OfficeAddress = "123 Sports Way, Arena District, CA 90210",
                    GoogleMapsLocation = "19.1234, 72.8765",
                    FacebookUrl = "https://facebook.com/bookmyplay",
                    InstagramUrl = "https://instagram.com/bookmyplay",
                    TwitterUrl = "https://twitter.com/bookmyplay",
                    LinkedinUrl = "https://linkedin.com/company/bookmyplay",
                    WhatsAppNumber = "+15550199000",
                    SupportEmail = "support@bookmyplay.com",
                    BusinessHours = "Mon - Sun: 7:00 AM - 10:00 PM"
                };
                await _repository.AddAsync(settings);
            }
            return Ok(settings);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSettings([FromBody] ContactSettings settings)
        {
            var list = await _repository.GetAllAsync();
            var existing = list.FirstOrDefault();
            if (existing == null)
            {
                existing = new ContactSettings();
                existing.CompanyName = settings.CompanyName;
                existing.Phone = settings.Phone;
                existing.Email = settings.Email;
                existing.OfficeAddress = settings.OfficeAddress;
                existing.GoogleMapsLocation = settings.GoogleMapsLocation;
                existing.FacebookUrl = settings.FacebookUrl;
                existing.InstagramUrl = settings.InstagramUrl;
                existing.TwitterUrl = settings.TwitterUrl;
                existing.LinkedinUrl = settings.LinkedinUrl;
                existing.WhatsAppNumber = settings.WhatsAppNumber;
                existing.SupportEmail = settings.SupportEmail;
                existing.BusinessHours = settings.BusinessHours;
                await _repository.AddAsync(existing);
            }
            else
            {
                existing.CompanyName = settings.CompanyName;
                existing.Phone = settings.Phone;
                existing.Email = settings.Email;
                existing.OfficeAddress = settings.OfficeAddress;
                existing.GoogleMapsLocation = settings.GoogleMapsLocation;
                existing.FacebookUrl = settings.FacebookUrl;
                existing.InstagramUrl = settings.InstagramUrl;
                existing.TwitterUrl = settings.TwitterUrl;
                existing.LinkedinUrl = settings.LinkedinUrl;
                existing.WhatsAppNumber = settings.WhatsAppNumber;
                existing.SupportEmail = settings.SupportEmail;
                existing.BusinessHours = settings.BusinessHours;
                await _repository.UpdateAsync(existing);
            }
            return Ok(existing);
        }
    }
}
