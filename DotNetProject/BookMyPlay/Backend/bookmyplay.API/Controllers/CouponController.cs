using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;

namespace bookmyplay.API.Controllers
{
    [ApiController]
    [Route("api/coupons")]
    public class CouponController : ControllerBase
    {
        private readonly ICouponRepository _couponRepository;

        public CouponController(ICouponRepository couponRepository)
        {
            _couponRepository = couponRepository;
        }

        [HttpGet("validate")]
        public async Task<IActionResult> ValidateCoupon([FromQuery] string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return BadRequest("Invalid Coupon Code");
            }

            var coupon = await _couponRepository.FindByCouponCodeAsync(code.Trim());
            if (coupon == null)
            {
                return BadRequest("Invalid Coupon Code");
            }

            if (!"ACTIVE".Equals(coupon.Status, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Coupon is inactive.");
            }

            var today = DateOnly.FromDateTime(DateTime.Today);
            if (coupon.ExpiryDate.HasValue && coupon.ExpiryDate.Value < today)
            {
                return BadRequest("Coupon is expired.");
            }

            if (coupon.UsageLimit.HasValue && coupon.UsageCount >= coupon.UsageLimit.Value)
            {
                return BadRequest("Coupon usage limit exceeded.");
            }

            return Ok(coupon);
        }
    }
}
