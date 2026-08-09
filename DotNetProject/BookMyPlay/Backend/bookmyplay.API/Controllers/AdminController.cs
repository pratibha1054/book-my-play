using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;
using bookmyplay.API.DTOs;

namespace bookmyplay.API.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet("dashboard")]
        public async Task<ActionResult<AdminDashboardResponse>> Dashboard()
        {
            var response = await _adminService.GetDashboardAsync();
            return Ok(response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginAdmin([FromBody] LoginRequest request)
        {
            try
            {
                var response = await _adminService.LoginAdminAsync(request);
                return Ok(response);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        // User Management
        [HttpGet("users")]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            var users = await _adminService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpGet("users/{id}")]
        public async Task<ActionResult<User>> GetUserById(long id)
        {
            try
            {
                var user = await _adminService.GetUserByIdAsync(id);
                return Ok(user);
            }
            catch (Exception e)
            {
                return NotFound(e.Message);
            }
        }

        [HttpPut("users/{id}")]
        public async Task<ActionResult<User>> UpdateUser(long id, [FromBody] User user)
        {
            try
            {
                var updated = await _adminService.UpdateUserAsync(id, user);
                return Ok(updated);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete("users/{id}")]
        public async Task<ActionResult<string>> DeleteUser(long id)
        {
            try
            {
                await _adminService.DeleteUserAsync(id);
                return Ok("User Deleted Successfully");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        // Vendor Management
        [HttpGet("vendors")]
        public async Task<ActionResult<IEnumerable<User>>> GetVendors()
        {
            var vendors = await _adminService.GetAllVendorsAsync();
            return Ok(vendors);
        }

        [HttpGet("vendors/{id}")]
        public async Task<ActionResult<User>> GetVendorById(long id)
        {
            try
            {
                var vendor = await _adminService.GetVendorByIdAsync(id);
                return Ok(vendor);
            }
            catch (Exception e)
            {
                return NotFound(e.Message);
            }
        }

        [HttpPut("vendors/{id}")]
        public async Task<ActionResult<User>> UpdateVendor(long id, [FromBody] User vendor)
        {
            try
            {
                var updated = await _adminService.UpdateVendorAsync(id, vendor);
                return Ok(updated);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete("vendors/{id}")]
        public async Task<ActionResult<string>> DeleteVendor(long id)
        {
            try
            {
                await _adminService.DeleteVendorAsync(id);
                return Ok("Vendor Deleted Successfully");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        // Venue Management
        [HttpGet("venues")]
        public async Task<ActionResult<IEnumerable<Venue>>> GetVenues()
        {
            var venues = await _adminService.GetAllVenuesAsync();
            return Ok(venues);
        }

        [HttpGet("venues/{id}")]
        public async Task<ActionResult<Venue>> GetVenueById(long id)
        {
            try
            {
                var venue = await _adminService.GetVenueByIdAsync(id);
                return Ok(venue);
            }
            catch (Exception e)
            {
                return NotFound(e.Message);
            }
        }

        [HttpPut("venues/{id}")]
        public async Task<ActionResult<Venue>> UpdateVenue(long id, [FromBody] Venue venue)
        {
            try
            {
                var updated = await _adminService.UpdateVenueAsync(id, venue);
                return Ok(updated);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete("venues/{id}")]
        public async Task<ActionResult<string>> DeleteVenue(long id)
        {
            try
            {
                await _adminService.DeleteVenueAsync(id);
                return Ok("Venue Deleted Successfully");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        // Category Management
        [HttpPost("categories")]
        public async Task<ActionResult<Category>> CreateCategory([FromBody] Category category)
        {
            try
            {
                var created = await _adminService.CreateCategoryAsync(category);
                return Ok(created);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet("categories")]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
        {
            var categories = await _adminService.GetAllCategoriesAsync();
            return Ok(categories);
        }

        [HttpPut("categories/{id}")]
        public async Task<ActionResult<Category>> UpdateCategory(long id, [FromBody] Category category)
        {
            try
            {
                var updated = await _adminService.UpdateCategoryAsync(id, category);
                return Ok(updated);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete("categories/{id}")]
        public async Task<ActionResult<string>> DeleteCategory(long id)
        {
            try
            {
                await _adminService.DeleteCategoryAsync(id);
                return Ok("Category Deleted Successfully");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        // Booking Management
        [HttpGet("bookings")]
        public async Task<ActionResult<IEnumerable<BookingResponse>>> GetBookings()
        {
            var bookings = await _adminService.GetAllBookingsAsync();
            return Ok(bookings);
        }

        [HttpGet("bookings/{id}")]
        public async Task<ActionResult<BookingResponse>> GetBookingById(long id)
        {
            try
            {
                var booking = await _adminService.GetBookingByIdAsync(id);
                return Ok(booking);
            }
            catch (Exception e)
            {
                return NotFound(e.Message);
            }
        }

        [HttpDelete("bookings/{id}")]
        public async Task<ActionResult<string>> DeleteBooking(long id)
        {
            try
            {
                await _adminService.DeleteBookingAsync(id);
                return Ok("Booking Deleted Successfully");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        // Payment Management
        [HttpGet("payments")]
        public async Task<ActionResult<IEnumerable<Payment>>> GetPayments()
        {
            var payments = await _adminService.GetAllPaymentsAsync();
            return Ok(payments);
        }

        [HttpGet("payments/{id}")]
        public async Task<ActionResult<Payment>> GetPaymentById(long id)
        {
            try
            {
                var payment = await _adminService.GetPaymentByIdAsync(id);
                return Ok(payment);
            }
            catch (Exception e)
            {
                return NotFound(e.Message);
            }
        }

        // Review Management
        [HttpGet("reviews")]
        public async Task<ActionResult<IEnumerable<Review>>> GetReviews()
        {
            var reviews = await _adminService.GetAllReviewsAsync();
            return Ok(reviews);
        }

        [HttpDelete("reviews/{id}")]
        public async Task<ActionResult<string>> DeleteReview(long id)
        {
            try
            {
                await _adminService.DeleteReviewAsync(id);
                return Ok("Review Deleted Successfully");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
