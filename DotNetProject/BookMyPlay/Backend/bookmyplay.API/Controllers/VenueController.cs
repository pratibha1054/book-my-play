using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using bookmyplay.API.Interfaces;
using bookmyplay.API.DTOs;
using bookmyplay.API.Models;

namespace bookmyplay.API.Controllers
{
    [ApiController]
    [Route("api/venues")]
    public class VenueController : ControllerBase
    {
        private readonly IVenueService _venueService;

        public VenueController(IVenueService venueService)
        {
            _venueService = venueService;
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddVenue(
            IFormFile? venue,
            IFormFile[] images,
            [FromForm] int coverIndex)
        {
            string venueJson = "";
            if (venue != null && venue.Length > 0)
            {
                using var reader = new System.IO.StreamReader(venue.OpenReadStream());
                venueJson = await reader.ReadToEndAsync();
            }
            else
            {
                if (Request.Form.TryGetValue("venue", out var val))
                {
                    venueJson = val.ToString();
                }
            }

            if (string.IsNullOrWhiteSpace(venueJson))
            {
                return BadRequest("Venue data is required.");
            }

            // Sanitize empty string numeric parameters to prevent System.Text.Json deserialization errors
            venueJson = venueJson
                .Replace("\"categoryId\":\"\"", "\"categoryId\":null")
                .Replace("\"vendorId\":\"\"", "\"vendorId\":null")
                .Replace("\"pricePerHour\":\"\"", "\"pricePerHour\":null")
                .Replace("\"slotDuration\":\"\"", "\"slotDuration\":null")
                .Replace("\"latitude\":\"\"", "\"latitude\":null")
                .Replace("\"longitude\":\"\"", "\"longitude\":null");

            try
            {
                var options = new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
                };
                var venueRequest = System.Text.Json.JsonSerializer.Deserialize<AddVenueRequest>(venueJson, options);
                if (venueRequest == null)
                {
                    return BadRequest("Invalid venue payload.");
                }

                var result = await _venueService.AddVenueAsync(venueRequest, images, coverIndex);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Venue>>> GetAllVenues()
        {
            var venues = await _venueService.GetAllVenuesAsync();
            return Ok(venues);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchVenues(
            [FromQuery] string? venueName,
            [FromQuery] string? city,
            [FromQuery] long? categoryId,
            [FromQuery] double? minPrice,
            [FromQuery] double? maxPrice,
            [FromQuery] int? rating,
            [FromQuery] bool? available,
            [FromQuery] int page = 0,
            [FromQuery] int size = 12,
            [FromQuery] string? sort = "idDesc")
        {
            var searchDTO = new VenueSearchDTO
            {
                VenueName = venueName,
                City = city,
                CategoryId = categoryId,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Rating = rating,
                Available = available
            };

            var result = await _venueService.SearchVenuesAsync(searchDTO, page, size);
            return Ok(result);
        }

        [HttpGet("vendor/{vendorId}")]
        public async Task<ActionResult<IEnumerable<Venue>>> GetVendorVenues(long vendorId)
        {
            var venues = await _venueService.GetVendorVenuesAsync(vendorId);
            return Ok(venues);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Venue>> GetVenueById(long id)
        {
            try
            {
                var venue = await _venueService.GetVenueByIdAsync(id);
                return Ok(venue);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateVenue(long id, [FromBody] AddVenueRequest request)
        {
            try
            {
                var result = await _venueService.UpdateVenueAsync(id, request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVenue(long id)
        {
            try
            {
                var result = await _venueService.DeleteVenueAsync(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
