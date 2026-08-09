using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using bookmyplay.API.Interfaces;
using bookmyplay.API.DTOs;
using bookmyplay.API.Exceptions;

namespace bookmyplay.API.Controllers
{
    [ApiController]
    [Route("api/bookings")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBooking([FromBody] CreateBookingRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request is null");
            }
            try
            {
                var response = await _bookingService.CreateBookingAsync(request);
                return Ok(response);
            }
            catch (SlotAlreadyBookedException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<BookingResponse>>> GetBookings(long userId)
        {
            var bookings = await _bookingService.GetBookingsByUserAsync(userId);
            return Ok(bookings);
        }

        [HttpGet("vendor/{vendorId}")]
        public async Task<ActionResult<IEnumerable<BookingResponse>>> GetBookingsByVendor(long vendorId)
        {
            var bookings = await _bookingService.GetBookingsByVendorAsync(vendorId);
            return Ok(bookings);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookingResponse>> GetBookingById(long id)
        {
            try
            {
                var booking = await _bookingService.GetBookingByIdAsync(id);
                return Ok(booking);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPut("{bookingId}/cancel")]
        public async Task<ActionResult<string>> CancelBooking(long bookingId)
        {
            try
            {
                var result = await _bookingService.CancelBookingAsync(bookingId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("reschedule/{id}")]
        public async Task<ActionResult<string>> RescheduleBooking(long id, [FromQuery] long newSlotId)
        {
            try
            {
                var result = await _bookingService.RescheduleBookingAsync(id, newSlotId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
