namespace bookmyplay.API.DTOs
{
    public class VendorStatsResponse
    {
        public long TotalVenues { get; set; }
        public long TotalBookings { get; set; }
        public double TotalEarnings { get; set; }
        public long UpcomingBookings { get; set; }
    }
}
