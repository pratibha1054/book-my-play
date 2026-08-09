using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace bookmyplay.API.Models
{
    [Table("venue_images")]
    public class VenueImage
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [Column("venue_id")]
        public long VenueId { get; set; }

        [ForeignKey("VenueId")]
        [JsonIgnore]
        public Venue Venue { get; set; } = null!;

        [Required]
        public string ImagePath { get; set; } = string.Empty;

        public bool IsCover { get; set; } = false;
    }
}
