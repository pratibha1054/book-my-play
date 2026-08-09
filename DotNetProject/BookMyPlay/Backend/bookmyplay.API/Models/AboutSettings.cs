using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookmyplay.API.Models
{
    [Table("about_settings")]
    public class AboutSettings
    {
        [Key]
        public long Id { get; set; }

        public string? Title { get; set; }

        [MaxLength(3000)]
        public string? Description { get; set; }

        [MaxLength(1000)]
        public string? Mission { get; set; }

        [MaxLength(1000)]
        public string? Vision { get; set; }

        [MaxLength(1000)]
        public string? CompanyValues { get; set; }

        public string? ImageUrl { get; set; }
    }
}
