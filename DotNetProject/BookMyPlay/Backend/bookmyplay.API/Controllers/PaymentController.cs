using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;

namespace bookmyplay.API.Controllers
{
    [ApiController]
    [Route("api/payment")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly ICouponRepository _couponRepository;

        public PaymentController(
            IPaymentRepository paymentRepository,
            IBookingRepository bookingRepository,
            ICouponRepository couponRepository)
        {
            _paymentRepository = paymentRepository;
            _bookingRepository = bookingRepository;
            _couponRepository = couponRepository;
        }

        [HttpPost("create-order")]
        public IActionResult CreateOrder([FromBody] PaymentOrderRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request is null");
            }
            // Simulating Razorpay order creation
            string mockOrderId = "order_" + Guid.NewGuid().ToString().Replace("-", "").Substring(0, 16);

            var response = new Dictionary<string, object>
            {
                { "orderId", mockOrderId },
                { "amount", request.Amount },
                { "currency", "INR" },
                { "bookingId", request.BookingId }
            };

            return Ok(response);
        }

        [HttpPost("verify")]
        public async Task<IActionResult> VerifyPayment([FromBody] PaymentVerificationRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request is null");
            }

            // Simulating signature verification. We assume it matches for local mock environment.
            var payment = new Payment
            {
                PaymentId = request.RazorpayPaymentId ?? string.Empty,
                BookingId = request.BookingId,
                Amount = request.Amount,
                PaymentMethod = request.PaymentMethod ?? "UPI",
                PaymentStatus = "SUCCESS",
                TransactionId = request.RazorpayOrderId ?? string.Empty,
                PaymentDate = DateTime.Now
            };

            await _paymentRepository.AddAsync(payment);

            // Update the booking status to CONFIRMED
            var booking = await _bookingRepository.GetByIdAsync(request.BookingId);
            if (booking == null)
            {
                return NotFound("Booking not found");
            }
            booking.BookingStatus = BookingStatus.CONFIRMED;
            await _bookingRepository.UpdateAsync(booking);

            // Increment coupon usage count if applied
            if (!string.IsNullOrWhiteSpace(booking.CouponCode))
            {
                var coupon = await _couponRepository.FindByCouponCodeAsync(booking.CouponCode.Trim());
                if (coupon != null)
                {
                    coupon.UsageCount = coupon.UsageCount + 1;
                    if (coupon.UsageLimit.HasValue && coupon.UsageCount >= coupon.UsageLimit.Value)
                    {
                        coupon.Status = "INACTIVE";
                    }
                    await _couponRepository.UpdateAsync(coupon);
                }
            }

            var response = new Dictionary<string, object>
            {
                { "message", "Payment Verification Successful" },
                { "paymentId", payment.Id }
            };

            return Ok(response);
        }

        [HttpGet("history")]
        public async Task<ActionResult<IEnumerable<Payment>>> GetPaymentHistory()
        {
            var history = await _paymentRepository.GetAllAsync();
            return Ok(history);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Payment>> GetPaymentById(long id)
        {
            var payment = await _paymentRepository.GetByIdAsync(id);
            if (payment == null)
            {
                return NotFound("Payment log not found");
            }
            return Ok(payment);
        }

        [HttpPost("refund/{id}")]
        public async Task<IActionResult> RefundPayment(long id)
        {
            var payment = await _paymentRepository.GetByIdAsync(id);
            if (payment == null)
            {
                return NotFound("Payment log not found");
            }

            payment.PaymentStatus = "REFUNDED";
            await _paymentRepository.UpdateAsync(payment);

            // Cancel associated booking
            var booking = await _bookingRepository.GetByIdAsync(payment.BookingId);
            if (booking == null)
            {
                return NotFound("Booking not found");
            }
            booking.BookingStatus = BookingStatus.CANCELLED;
            await _bookingRepository.UpdateAsync(booking);

            var response = new Dictionary<string, object>
            {
                { "message", "Refund Processed Successfully" },
                { "paymentStatus", "REFUNDED" }
            };

            return Ok(response);
        }

        public class PaymentOrderRequest
        {
            public long BookingId { get; set; }
            public double Amount { get; set; }
        }

        public class PaymentVerificationRequest
        {
            public string? RazorpayPaymentId { get; set; }
            public string? RazorpayOrderId { get; set; }
            public string? RazorpaySignature { get; set; }
            public long BookingId { get; set; }
            public double Amount { get; set; }
            public string? PaymentMethod { get; set; }
        }
    }
}
