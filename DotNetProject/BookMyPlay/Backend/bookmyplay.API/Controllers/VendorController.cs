using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using bookmyplay.API.Interfaces;
using bookmyplay.API.DTOs;

namespace bookmyplay.API.Controllers
{
    [ApiController]
    [Route("api/vendor")]
    public class VendorController : ControllerBase
    {
        private readonly IVendorService _vendorService;

        public VendorController(IVendorService vendorService)
        {
            _vendorService = vendorService;
        }

        [HttpGet("{vendorId}/stats")]
        public async Task<ActionResult<VendorStatsResponse>> GetStats(long vendorId)
        {
            var stats = await _vendorService.GetVendorStatsAsync(vendorId);
            return Ok(stats);
        }
    }
}
