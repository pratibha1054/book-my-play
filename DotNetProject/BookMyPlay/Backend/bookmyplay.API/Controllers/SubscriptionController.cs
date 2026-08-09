using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;
using System.Text.Json.Nodes;

namespace bookmyplay.API.Controllers
{
    [ApiController]
    [Route("api/subscriptions")]
    public class SubscriptionController : ControllerBase
    {
        private readonly ISubscriptionPlanRepository _planRepository;
        private readonly IVendorSubscriptionRepository _subscriptionRepository;
        private readonly IUserRepository _userRepository;

        public SubscriptionController(
            ISubscriptionPlanRepository planRepository,
            IVendorSubscriptionRepository subscriptionRepository,
            IUserRepository userRepository)
        {
            _planRepository = planRepository;
            _subscriptionRepository = subscriptionRepository;
            _userRepository = userRepository;
        }

        // --- PLANS CRUD ---
        [HttpGet("plans")]
        public async Task<ActionResult<IEnumerable<SubscriptionPlan>>> GetPlans()
        {
            await SeedPlansIfEmptyAsync();
            var plans = await _planRepository.GetAllAsync();
            return Ok(plans);
        }

        [HttpPost("plans")]
        public async Task<ActionResult<SubscriptionPlan>> CreatePlan([FromBody] SubscriptionPlan plan)
        {
            if (plan == null)
            {
                return BadRequest("Plan is null");
            }
            if (string.IsNullOrEmpty(plan.Status))
            {
                plan.Status = "ACTIVE";
            }
            await _planRepository.AddAsync(plan);
            return Ok(plan);
        }

        [HttpPut("plans/{id}")]
        public async Task<ActionResult<SubscriptionPlan>> UpdatePlan(long id, [FromBody] SubscriptionPlan planDetails)
        {
            var plan = await _planRepository.GetByIdAsync(id);
            if (plan == null)
            {
                return NotFound("Plan Not Found");
            }
            plan.PlanName = planDetails.PlanName;
            plan.Duration = planDetails.Duration;
            plan.Price = planDetails.Price;
            plan.Description = planDetails.Description;
            plan.Status = planDetails.Status;
            await _planRepository.UpdateAsync(plan);
            return Ok(plan);
        }

        [HttpDelete("plans/{id}")]
        public async Task<ActionResult<string>> DeletePlan(long id)
        {
            var plan = await _planRepository.GetByIdAsync(id);
            if (plan != null)
            {
                await _planRepository.DeleteAsync(plan);
            }
            return Ok("Plan deleted successfully");
        }

        // --- VENDOR PURCHASE & STATUS ---
        [HttpPost("purchase")]
        public async Task<IActionResult> PurchaseSubscription([FromBody] JsonNode payload)
        {
            if (payload == null || payload["vendorId"] == null || payload["planId"] == null || payload["transactionId"] == null)
            {
                return BadRequest("Invalid request payload.");
            }

            long vendorId = (long)payload["vendorId"]!;
            long planId = (long)payload["planId"]!;
            string transactionId = payload["transactionId"]!.ToString();

            var plan = await _planRepository.GetByIdAsync(planId);
            if (plan == null)
            {
                return NotFound("Plan Not Found");
            }

            string planType = "BASIC";
            string nameLower = plan.PlanName.ToLower();
            if (nameLower.Contains("premium") || nameLower.Contains("yearly"))
            {
                planType = "PREMIUM";
            }
            else if (nameLower.Contains("standard") || nameLower.Contains("quarterly") || nameLower.Contains("half-year"))
            {
                planType = "STANDARD";
            }

            var sub = new VendorSubscription
            {
                VendorId = vendorId,
                PlanId = planId,
                Amount = plan.Price,
                PaymentDate = DateTime.Now,
                PaymentStatus = "PENDING",
                Status = "PENDING",
                PlanType = planType,
                TransactionId = transactionId,
                PlanName = plan.PlanName
            };

            await _subscriptionRepository.AddAsync(sub);
            return Ok(sub);
        }

        [HttpPost("subscribe")]
        public async Task<IActionResult> SubscribeVendor([FromBody] JsonNode payload)
        {
            if (payload == null || payload["vendorId"] == null || payload["planId"] == null)
            {
                return BadRequest("Invalid request payload.");
            }

            long vendorId = (long)payload["vendorId"]!;
            long planId = (long)payload["planId"]!;

            var plan = await _planRepository.GetByIdAsync(planId);
            if (plan == null)
            {
                return NotFound("Plan Not Found");
            }

            var otherSubs = (await _subscriptionRepository.FindByVendorIdAsync(vendorId)).ToList();
            foreach (var other in otherSubs)
            {
                if ("ACTIVE".Equals(other.Status, StringComparison.OrdinalIgnoreCase) || "PENDING".Equals(other.Status, StringComparison.OrdinalIgnoreCase))
                {
                    other.Status = "EXPIRED";
                    other.PaymentStatus = "EXPIRED";
                    await _subscriptionRepository.UpdateAsync(other);
                }
            }

            string planType = "BASIC";
            string nameLower = plan.PlanName.ToLower();
            if (nameLower.Contains("premium") || nameLower.Contains("yearly"))
            {
                planType = "PREMIUM";
            }
            else if (nameLower.Contains("standard") || nameLower.Contains("quarterly") || nameLower.Contains("half-year"))
            {
                planType = "STANDARD";
            }

            if (!plan.Duration.HasValue)
            {
                return BadRequest("Subscription plan duration is missing.");
            }

            var sub = new VendorSubscription
            {
                VendorId = vendorId,
                PlanId = planId,
                Amount = plan.Price,
                PaymentDate = DateTime.Now,
                ExpiryDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(plan.Duration.Value)),
                PaymentStatus = "APPROVED",
                Status = "ACTIVE",
                PlanType = planType,
                TransactionId = "SUB_" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                PlanName = plan.PlanName
            };

            await _subscriptionRepository.AddAsync(sub);
            return Ok(sub);
        }

        [HttpGet("vendor/{vendorId}")]
        public async Task<IActionResult> GetVendorSubscriptionStatus(long vendorId)
        {
            var subs = (await _subscriptionRepository.FindByVendorIdAsync(vendorId)).ToList();

            var activeSub = subs
                .Where(s => "ACTIVE".Equals(s.Status, StringComparison.OrdinalIgnoreCase) || "APPROVED".Equals(s.PaymentStatus, StringComparison.OrdinalIgnoreCase))
                .Where(s => s.ExpiryDate.HasValue)
                .OrderByDescending(s => s.PaymentDate)
                .FirstOrDefault();

            if (activeSub != null)
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                if (activeSub.ExpiryDate!.Value < today)
                {
                    activeSub.Status = "EXPIRED";
                    activeSub.PaymentStatus = "EXPIRED";
                    await _subscriptionRepository.UpdateAsync(activeSub);

                    return Ok(new
                    {
                        active = false,
                        status = "EXPIRED",
                        planName = activeSub.PlanName,
                        planType = activeSub.PlanType ?? "BASIC",
                        expiryDate = activeSub.ExpiryDate.ToString(),
                        daysRemaining = 0,
                        subscription = activeSub
                    });
                }

                long daysRemaining = activeSub.ExpiryDate.Value.DayNumber - today.DayNumber;
                if (!"ACTIVE".Equals(activeSub.Status, StringComparison.OrdinalIgnoreCase))
                {
                    activeSub.Status = "ACTIVE";
                    await _subscriptionRepository.UpdateAsync(activeSub);
                }

                return Ok(new
                {
                    active = true,
                    status = "ACTIVE",
                    planName = activeSub.PlanName,
                    planType = activeSub.PlanType ?? "BASIC",
                    expiryDate = activeSub.ExpiryDate.ToString(),
                    daysRemaining = daysRemaining,
                    subscription = activeSub
                });
            }

            var pendingSub = subs
                .Where(s => "PENDING".Equals(s.PaymentStatus, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(s => s.PaymentDate)
                .FirstOrDefault();

            if (pendingSub != null)
            {
                return Ok(new
                {
                    active = false,
                    status = "PENDING",
                    planName = pendingSub.PlanName,
                    planType = pendingSub.PlanType ?? "BASIC",
                    subscription = pendingSub
                });
            }

            var expiredSub = subs
                .Where(s => "EXPIRED".Equals(s.Status, StringComparison.OrdinalIgnoreCase) || "EXPIRED".Equals(s.PaymentStatus, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(s => s.PaymentDate)
                .FirstOrDefault();

            if (expiredSub != null)
            {
                return Ok(new
                {
                    active = false,
                    status = "EXPIRED",
                    planName = expiredSub.PlanName,
                    planType = expiredSub.PlanType ?? "BASIC",
                    expiryDate = expiredSub.ExpiryDate != null ? expiredSub.ExpiryDate.ToString() : "N/A",
                    daysRemaining = 0,
                    subscription = expiredSub
                });
            }

            return Ok(new { active = false, status = "NONE", daysRemaining = 0 });
        }

        // --- ADMIN PAYMENTS MANAGEMENT ---
        [HttpGet("admin/payments")]
        public async Task<IActionResult> GetSubscriptionPayments()
        {
            var subs = (await _subscriptionRepository.GetAllAsync()).ToList();
            var result = new List<object>();
            foreach (var s in subs)
            {
                string vendorName = "N/A";
                string businessName = "N/A";
                if (s.VendorId.HasValue)
                {
                    var vendorOpt = await _userRepository.GetByIdAsync(s.VendorId.Value);
                    if (vendorOpt != null)
                    {
                        vendorName = vendorOpt.FullName;
                        businessName = vendorOpt.BusinessName ?? "N/A";
                    }
                }
                result.Add(new
                {
                    id = s.Id,
                    vendorId = s.VendorId,
                    vendorName = vendorName,
                    businessName = businessName,
                    planName = s.PlanName,
                    amount = s.Amount,
                    paymentDate = s.PaymentDate?.ToString("yyyy-MM-dd HH:mm:ss"),
                    expiryDate = s.ExpiryDate != null ? s.ExpiryDate.ToString() : "N/A",
                    paymentStatus = s.PaymentStatus,
                    transactionId = s.TransactionId,
                    status = s.Status ?? "ACTIVE",
                    planType = s.PlanType ?? "BASIC"
                });
            }
            return Ok(result);
        }

        [HttpPut("admin/payments/{id}")]
        public async Task<IActionResult> UpdatePaymentStatus(long id, [FromBody] JsonNode payload)
        {
            if (payload == null || payload["status"] == null)
            {
                return BadRequest("Status payload is null");
            }
            string status = payload["status"]!.ToString(); // APPROVED or REJECTED
            var sub = await _subscriptionRepository.GetByIdAsync(id);
            if (sub == null)
            {
                return NotFound("Subscription Log Not Found");
            }

            sub.PaymentStatus = status.ToUpper();

            if ("APPROVED".Equals(status, StringComparison.OrdinalIgnoreCase))
            {
                var plan = await _planRepository.GetByIdAsync(sub.PlanId ?? 0);
                if (plan == null)
                {
                    return NotFound("Plan Not Found");
                }

                var otherSubs = (await _subscriptionRepository.FindByVendorIdAsync(sub.VendorId ?? 0)).ToList();
                foreach (var other in otherSubs)
                {
                    if (!other.Id.Equals(sub.Id) && "ACTIVE".Equals(other.Status, StringComparison.OrdinalIgnoreCase))
                    {
                        other.Status = "EXPIRED";
                        other.PaymentStatus = "EXPIRED";
                        await _subscriptionRepository.UpdateAsync(other);
                    }
                }

                if (!plan.Duration.HasValue)
                {
                    return BadRequest("Subscription plan duration is missing.");
                }

                sub.Status = "ACTIVE";
                sub.ExpiryDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(plan.Duration.Value));
            }
            else if ("REJECTED".Equals(status, StringComparison.OrdinalIgnoreCase))
            {
                sub.Status = "CANCELLED";
            }

            await _subscriptionRepository.UpdateAsync(sub);
            return Ok(sub);
        }

        private async Task SeedPlansIfEmptyAsync()
        {
            var plans = await _planRepository.GetAllAsync();
            if (!plans.Any())
            {
                await _planRepository.AddAsync(new SubscriptionPlan { PlanName = "Monthly Plan", Duration = 1, Price = 499.0, Description = "Perfect for checking out our booking reach", Status = "ACTIVE" });
                await _planRepository.AddAsync(new SubscriptionPlan { PlanName = "Quarterly Plan (3 Months)", Duration = 3, Price = 1299.0, Description = "Great choice to start seasonal bookings", Status = "ACTIVE" });
                await _planRepository.AddAsync(new SubscriptionPlan { PlanName = "Half-Year Plan (6 Months)", Duration = 6, Price = 2399.0, Description = "Best value for regular stadium managers", Status = "ACTIVE" });
                await _planRepository.AddAsync(new SubscriptionPlan { PlanName = "Yearly Plan (12 Months)", Duration = 12, Price = 4499.0, Description = "Top-tier profile exposure & all-inclusive support", Status = "ACTIVE" });
            }
        }
    }
}
