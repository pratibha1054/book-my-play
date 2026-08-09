using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookmyplay.API.Models
{
    [Table("vendor_subscriptions")]
    public class VendorSubscription
    {
        [Key]
        public long Id { get; set; }

        public long? VendorId { get; set; }
        public long? PlanId { get; set; }
        public double? Amount { get; set; }
        public DateTime? PaymentDate { get; set; }
        public DateOnly? ExpiryDate { get; set; }
        public string? PaymentStatus { get; set; } // PENDING, APPROVED, REJECTED
        public string? TransactionId { get; set; }
        public string? PlanName { get; set; }
        public string? Status { get; set; } // ACTIVE, EXPIRED, PENDING, CANCELLED
        public string? PlanType { get; set; } // FREE_TRIAL, BASIC, STANDARD, PREMIUM
    }
}
