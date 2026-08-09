using Microsoft.AspNetCore.Mvc;
using bookmyplay.API.Interfaces;
using bookmyplay.API.DTOs;
using System.Threading.Tasks;

namespace bookmyplay.API.Controllers
{
    [ApiController]
    [Route("api/ai")]
    public class AIChatController : ControllerBase
    {
        private readonly IAIService _aiService;

        public AIChatController(IAIService aiService)
        {
            _aiService = aiService;
        }

        [HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] AIChatRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest("Message cannot be empty.");
            }
            var reply = await _aiService.GetAIChatResponseAsync(request.Message);
            return Ok(new AIChatResponse { Reply = reply });
        }
    }
}
