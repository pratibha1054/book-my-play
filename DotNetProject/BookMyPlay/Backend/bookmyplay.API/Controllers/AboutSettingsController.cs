using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;

namespace bookmyplay.API.Controllers
{
    [ApiController]
    [Route("api/about-settings")]
    public class AboutSettingsController : ControllerBase
    {
        private readonly IAboutSettingsRepository _repository;

        public AboutSettingsController(IAboutSettingsRepository repository)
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
                settings = new AboutSettings
                {
                    Title = "About BookMyPlay",
                    Description = "BookMyPlay connects sports enthusiasts with trusted venue owners through a seamless online booking platform. Our goal is to simplify sports venue discovery, enable real-time slot booking, and help venue owners efficiently manage their facilities and reservations.",
                    Mission = "Make sports accessible through fast and reliable venue booking.",
                    Vision = "Become India's most trusted sports venue booking platform.",
                    CompanyValues = "Encourage healthy lifestyles by making sports more accessible.",
                    ImageUrl = ""
                };
                await _repository.AddAsync(settings);
            }
            return Ok(settings);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSettings([FromBody] AboutSettings settings)
        {
            var list = await _repository.GetAllAsync();
            var existing = list.FirstOrDefault();
            if (existing == null)
            {
                existing = new AboutSettings();
                existing.Title = settings.Title;
                existing.Description = settings.Description;
                existing.Mission = settings.Mission;
                existing.Vision = settings.Vision;
                existing.CompanyValues = settings.CompanyValues;
                existing.ImageUrl = settings.ImageUrl;
                await _repository.AddAsync(existing);
            }
            else
            {
                existing.Title = settings.Title;
                existing.Description = settings.Description;
                existing.Mission = settings.Mission;
                existing.Vision = settings.Vision;
                existing.CompanyValues = settings.CompanyValues;
                existing.ImageUrl = settings.ImageUrl;
                await _repository.UpdateAsync(existing);
            }
            return Ok(existing);
        }
    }
}
