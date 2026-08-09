using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace bookmyplay.API.Models
{
    [Table("reviews")]
    public class Review
    {
        [Key]
        public long Id { get; set; }

        [Column("user_id")]
        public long? UserId { get; set; }

        public int? Rating { get; set; }

        public string? Title { get; set; }

        [Column("booking_id")]
        public long? BookingId { get; set; }

        [MaxLength(1000)]
        public string? Comment { get; set; }

        public string? VendorReply { get; set; }

        [Column("reply_at")]
        public DateTime? ReplyAt { get; set; }

        public bool IsHidden { get; set; } = false;

        [Required]
        [Column("venue_id")]
        public long VenueId { get; set; }

        [ForeignKey("VenueId")]
        [JsonIgnore]
        public Venue Venue { get; set; } = null!;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [NotMapped]
        public string? UserName { get; set; }

        [NotMapped]
        public string? VenueName { get; set; }

        [NotMapped]
        public string? UserAvatar { get; set; }

        [NotMapped]
        public DateOnly? BookingDate { get; set; }
    }
}
