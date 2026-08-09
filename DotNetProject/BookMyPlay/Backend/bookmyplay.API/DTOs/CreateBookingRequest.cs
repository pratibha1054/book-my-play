using System;

namespace bookmyplay.API.DTOs
{
    public class CreateBookingRequest
    {
        public long? UserId { get; set; }
        public long? VenueId { get; set; }
        public DateOnly? BookingDate { get; set; }
        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        public long? SlotId { get; set; }
        public string? CouponCode { get; set; }
    }
}
