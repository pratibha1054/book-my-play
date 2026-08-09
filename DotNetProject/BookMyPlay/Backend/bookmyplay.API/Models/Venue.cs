using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace bookmyplay.API.Models
{
    [Table("venues")]
    public class Venue
    {
        [Key]
        public long Id { get; set; }

        public long? VendorId { get; set; }

        [Required]
        public string VenueName { get; set; } = string.Empty;

        [Required]
        [Column("category_id")]
        public long CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category Category { get; set; } = null!;

        [Required]
        public string City { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        public double? PricePerHour { get; set; }

        public string? ImageUrl { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public string? State { get; set; }

        public string? Country { get; set; }

        public string? PostalCode { get; set; }

        public string? OpenTime { get; set; }

        public string? CloseTime { get; set; }

        public int? SlotDuration { get; set; }

        [JsonIgnore]
        public List<VenueImage> Images { get; set; } = new();

        [JsonIgnore]
        public List<Review> Reviews { get; set; } = new();

        [Required]
        public string Status { get; set; } = "PENDING"; // PENDING, APPROVED, REJECTED

        [Required]
        public string Tag { get; set; } = "NEW"; // FEATURED, TRENDING, RECOMMENDED, POPULAR, NEW

        public double AverageRating { get; set; } = 0.0;

        public int TotalReviews { get; set; } = 0;
    }
}
