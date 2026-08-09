using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookmyplay.API.Models
{
    [Table("sport_category_requests")]
    public class SportCategoryRequest
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [Column("sport_name")]
        public string SportName { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        [Column("requested_by_vendor_id")]
        public long RequestedByVendorId { get; set; }

        [Required]
        public string Status { get; set; } = "PENDING"; // PENDING, APPROVED, REJECTED

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
