using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookmyplay.API.Models
{
    [Table("bookings")]
    public class Booking
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [Column("user_id")]
        public long UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; } = null!;

        [Required]
        [Column("venue_id")]
        public long VenueId { get; set; }

        [ForeignKey("VenueId")]
        public Venue Venue { get; set; } = null!;

        public DateOnly? BookingDate { get; set; }

        public TimeOnly? StartTime { get; set; }

        public TimeOnly? EndTime { get; set; }

        public double? TotalPrice { get; set; }

        public double? OriginalAmount { get; set; }
        public double? DiscountAmount { get; set; }
        public string? CouponCode { get; set; }
        public double? FinalAmountPaid { get; set; }

        [Required]
        public BookingStatus BookingStatus { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("slot_id")]
        public long? SlotId { get; set; }

        [ForeignKey("SlotId")]
        public Slot? Slot { get; set; }

        [NotMapped]
        public string? CustomerName { get; set; }

        [NotMapped]
        public string? VendorName { get; set; }

        [NotMapped]
        public string? UserName { get; set; }
    }
}
