namespace bookmyplay.API.DTOs
{
    public class AddVenueRequest
    {
        public long? VendorId { get; set; }
        public string? VenueName { get; set; }
        public long? CategoryId { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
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
        public string? Status { get; set; }
    }
}
