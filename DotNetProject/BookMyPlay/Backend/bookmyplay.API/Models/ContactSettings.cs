using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookmyplay.API.Models
{
    [Table("contact_settings")]
    public class ContactSettings
    {
        [Key]
        public long Id { get; set; }

        public string? CompanyName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? OfficeAddress { get; set; }
        public string? GoogleMapsLocation { get; set; }
        public string? FacebookUrl { get; set; }
        public string? InstagramUrl { get; set; }
        public string? TwitterUrl { get; set; }
        public string? LinkedinUrl { get; set; }
        public string? WhatsAppNumber { get; set; }
        public string? SupportEmail { get; set; }
        public string? BusinessHours { get; set; }
    }
}
