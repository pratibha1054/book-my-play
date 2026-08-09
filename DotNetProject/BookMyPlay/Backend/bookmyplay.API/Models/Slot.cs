using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookmyplay.API.Models
{
    [Table("slots")]
    public class Slot
    {
        [Key]
        public long Id { get; set; }

        public long? VenueId { get; set; }

        public DateOnly? SlotDate { get; set; }

        public TimeOnly? StartTime { get; set; }

        public TimeOnly? EndTime { get; set; }

        public bool IsBooked { get; set; } = false;
    }
}
