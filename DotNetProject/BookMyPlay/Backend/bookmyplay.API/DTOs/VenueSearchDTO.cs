namespace bookmyplay.API.DTOs
{
    public class VenueSearchDTO
    {
        public string? VenueName { get; set; }
        public string? City { get; set; }
        public long? CategoryId { get; set; }
        public double? MinPrice { get; set; }
        public double? MaxPrice { get; set; }
        public int? Rating { get; set; }
        public bool? Available { get; set; }
    }
}
