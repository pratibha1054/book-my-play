using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;
using System.Text.Json.Nodes;
using bookmyplay.API.Helpers;

namespace bookmyplay.API.Controllers
{
    [ApiController]
    [Route("api/admin/extended")]
    public class AdminExtendedController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IReviewRepository _reviewRepository;
        private readonly IVenueRepository _venueRepository;
        private readonly ICouponRepository _couponRepository;
        private readonly IPasswordEncoder _passwordEncoder;

        public AdminExtendedController(
            IUserRepository userRepository,
            IBookingRepository bookingRepository,
            IReviewRepository reviewRepository,
            IVenueRepository venueRepository,
            ICouponRepository couponRepository,
            IPasswordEncoder passwordEncoder)
        {
            _userRepository = userRepository;
            _bookingRepository = bookingRepository;
            _reviewRepository = reviewRepository;
            _venueRepository = venueRepository;
            _couponRepository = couponRepository;
            _passwordEncoder = passwordEncoder;
        }

        // --- USER / VENDOR OPERATIONS ---
        [HttpPut("users/{id}/block")]
        public async Task<IActionResult> BlockUser(long id, [FromQuery] string actor = "admin")
        {
            var u = await _userRepository.GetByIdAsync(id);
            if (u == null)
            {
                return NotFound("User not found");
            }
            u.IsBlocked = true;
            await _userRepository.UpdateAsync(u);
            return Ok(new { message = "User blocked successfully" });
        }

        [HttpPut("users/{id}/unblock")]
        public async Task<IActionResult> UnblockUser(long id, [FromQuery] string actor = "admin")
        {
            var u = await _userRepository.GetByIdAsync(id);
            if (u == null)
            {
                return NotFound("User not found");
            }
            u.IsBlocked = false;
            await _userRepository.UpdateAsync(u);
            return Ok(new { message = "User unblocked successfully" });
        }

        [HttpPut("users/{id}/reset-password")]
        public async Task<IActionResult> ResetPassword(long id, [FromBody] JsonNode payload, [FromQuery] string actor = "admin")
        {
            var u = await _userRepository.GetByIdAsync(id);
            if (u == null)
            {
                return NotFound("User not found");
            }
            string newPass = payload?["password"]?.ToString() ?? "BookMyPlay@123";
            u.Password = _passwordEncoder.Encode(newPass);
            await _userRepository.UpdateAsync(u);
            return Ok(new { message = "Password reset successfully. Default: " + newPass });
        }

        [HttpGet("users/{id}/bookings")]
        public async Task<ActionResult<IEnumerable<Booking>>> GetUserBookings(long id)
        {
            var u = await _userRepository.GetByIdAsync(id);
            if (u == null)
            {
                return NotFound("User not found");
            }
            var bookings = await _bookingRepository.FindByUserIdAsync(id);
            return Ok(bookings);
        }

        [HttpGet("users/{id}/reviews")]
        public async Task<ActionResult<IEnumerable<Review>>> GetUserReviews(long id)
        {
            var u = await _userRepository.GetByIdAsync(id);
            if (u == null)
            {
                return NotFound("User not found");
            }
            var reviews = await _reviewRepository.FindByUserIdAsync(id);
            return Ok(reviews);
        }

        // --- VENUE APPROVAL & TAG SYSTEM ---
        [HttpGet("venues/pending")]
        public async Task<ActionResult<IEnumerable<Venue>>> GetPendingVenues()
        {
            var all = await _venueRepository.GetAllAsync();
            var pending = all
                .Where(v => "PENDING".Equals(v.Status, StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(v.Status))
                .ToList();
            return Ok(pending);
        }

        [HttpPut("venues/{id}/approve")]
        public async Task<IActionResult> ApproveVenue(long id, [FromQuery] string actor = "admin")
        {
            var v = await _venueRepository.GetByIdAsync(id);
            if (v == null)
            {
                return NotFound("Venue not found");
            }
            v.Status = "APPROVED";
            await _venueRepository.UpdateAsync(v);
            return Ok(new { message = "Venue approved successfully" });
        }

        [HttpPut("venues/{id}/reject")]
        public async Task<IActionResult> RejectVenue(long id, [FromQuery] string actor = "admin")
        {
            var v = await _venueRepository.GetByIdAsync(id);
            if (v == null)
            {
                return NotFound("Venue not found");
            }
            v.Status = "REJECTED";
            await _venueRepository.UpdateAsync(v);
            return Ok(new { message = "Venue rejected successfully" });
        }

        [HttpPut("venues/{id}/tag")]
        public async Task<IActionResult> TagVenue(long id, [FromQuery] string tag, [FromQuery] string actor = "admin")
        {
            var v = await _venueRepository.GetByIdAsync(id);
            if (v == null)
            {
                return NotFound("Venue not found");
            }
            v.Tag = tag.ToUpper();
            await _venueRepository.UpdateAsync(v);
            return Ok(new { message = "Venue tag updated successfully" });
        }

        // --- COUPON CRUD ---
        [HttpGet("coupons")]
        public async Task<ActionResult<IEnumerable<Coupon>>> GetCoupons()
        {
            var coupons = await _couponRepository.GetAllAsync();
            return Ok(coupons);
        }

        [HttpPost("coupons")]
        public async Task<ActionResult<Coupon>> CreateCoupon([FromBody] Coupon c)
        {
            if (c == null)
            {
                return BadRequest("Coupon is null");
            }
            if (string.IsNullOrEmpty(c.Status))
            {
                c.Status = "ACTIVE";
            }
            await _couponRepository.AddAsync(c);
            return Ok(c);
        }

        [HttpPut("coupons/{id}")]
        public async Task<ActionResult<Coupon>> UpdateCoupon(long id, [FromBody] Coupon details)
        {
            var c = await _couponRepository.GetByIdAsync(id);
            if (c == null)
            {
                return NotFound("Coupon not found");
            }
            c.CouponCode = details.CouponCode;
            c.Discount = details.Discount;
            c.ExpiryDate = details.ExpiryDate;
            c.UsageLimit = details.UsageLimit;
            c.Status = details.Status;
            c.Title = details.Title;
            c.Description = details.Description;
            c.MinOrderAmount = details.MinOrderAmount;
            c.ValidFrom = details.ValidFrom;
            c.TermsAndConditions = details.TermsAndConditions;
            await _couponRepository.UpdateAsync(c);
            return Ok(c);
        }

        [HttpDelete("coupons/{id}")]
        public async Task<IActionResult> DeleteCoupon(long id)
        {
            var c = await _couponRepository.GetByIdAsync(id);
            if (c != null)
            {
                await _couponRepository.DeleteAsync(c);
            }
            return Ok(new { message = "Coupon deleted successfully" });
        }
    }
}
