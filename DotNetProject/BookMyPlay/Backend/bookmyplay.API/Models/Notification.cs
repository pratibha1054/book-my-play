using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookmyplay.API.Models
{
    [Table("notifications")]
    public class Notification
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [Column("user_id")]
        public long UserId { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Message { get; set; } = string.Empty;

        public string? Type { get; set; } // BOOKING, PAYMENT, SYSTEM, REVIEW

        [Required]
        public string Status { get; set; } = "UNREAD"; // UNREAD, READ

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("read_at")]
        public DateTime? ReadAt { get; set; }
    }
}
