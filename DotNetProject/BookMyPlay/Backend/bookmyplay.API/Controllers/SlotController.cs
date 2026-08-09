using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;

namespace bookmyplay.API.Controllers
{
    [ApiController]
    [Route("api/slots")]
    public class SlotController : ControllerBase
    {
        private readonly ISlotService _slotService;
        private readonly ISlotRepository _slotRepository;

        public SlotController(ISlotService slotService, ISlotRepository slotRepository)
        {
            _slotService = slotService;
            _slotRepository = slotRepository;
        }

        [HttpGet("venue/{venueId}")]
        public async Task<ActionResult<IEnumerable<Slot>>> GetSlots(long venueId, [FromQuery] string? date)
        {
            DateOnly? localDate = null;
            if (!string.IsNullOrWhiteSpace(date))
            {
                if (DateOnly.TryParse(date, out var parsed))
                {
                    localDate = parsed;
                }
            }
            var slots = await _slotService.GetSlotsByVenueAsync(venueId, localDate);
            return Ok(slots);
        }

        [HttpPost]
        public async Task<IActionResult> AddSlot([FromBody] Slot slot)
        {
            if (slot == null)
            {
                return BadRequest("Slot is null");
            }
            await _slotRepository.AddAsync(slot);
            return Ok("Slot Added Successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSlot(long id)
        {
            var slot = await _slotRepository.GetByIdAsync(id);
            if (slot != null)
            {
                await _slotRepository.DeleteAsync(slot);
            }
            return Ok("Slot Deleted Successfully");
        }
    }
}
