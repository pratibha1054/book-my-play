using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookmyplay.API.Models
{
    [Table("payments")]
    public class Payment
    {
        [Key]
        public long Id { get; set; }

        public string? PaymentId { get; set; } // Razorpay payment ID

        [Required]
        [Column("booking_id")]
        public long BookingId { get; set; }

        [Required]
        public double Amount { get; set; }

        public string? PaymentMethod { get; set; }

        [Required]
        public string PaymentStatus { get; set; } = string.Empty; // SUCCESS, FAILED, REFUNDED

        public string? TransactionId { get; set; } // Razorpay transaction signature / order ID

        [Column("payment_date")]
        public DateTime? PaymentDate { get; set; } = DateTime.Now;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [NotMapped]
        public string? CustomerName { get; set; }

        [NotMapped]
        public string? VendorName { get; set; }

        [NotMapped]
        public string? VenueName { get; set; }
    }
}
