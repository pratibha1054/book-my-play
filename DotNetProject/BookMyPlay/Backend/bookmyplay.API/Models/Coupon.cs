using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookmyplay.API.Models
{
    [Table("coupons")]
    public class Coupon
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public string CouponCode { get; set; } = string.Empty;

        public double? Discount { get; set; } // Flat or percentage

        public DateOnly? ExpiryDate { get; set; }

        public int? UsageLimit { get; set; }

        public int UsageCount { get; set; } = 0;

        public string? Status { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        public double? MinOrderAmount { get; set; }

        public DateOnly? ValidFrom { get; set; }

        public string? TermsAndConditions { get; set; }
    }
}
