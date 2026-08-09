using System.Collections.Generic;

namespace bookmyplay.API.DTOs
{
    public class AdminDashboardResponse
    {
        public long TotalUsers { get; set; }
        public long TotalVendors { get; set; }
        public long ActiveVendors { get; set; }
        public long ExpiredVendors { get; set; }
        public long TotalVenues { get; set; }
        public long TotalBookings { get; set; }
        public long TodaysBookings { get; set; }
        public double TotalRevenue { get; set; }
        public double SubscriptionRevenue { get; set; }
        public double PlatformRevenue { get; set; }
        public long PendingVenueApprovals { get; set; }
        public long MonthlyBookings { get; set; }
        public long PendingPayments { get; set; }
        public long TotalReviews { get; set; }

        public List<MonthlyRevenueDTO>? MonthlyRevenue { get; set; }
        public List<MonthlyBookingDTO>? MonthlyBookingsOverTime { get; set; }
        public List<TopSportDTO>? TopSports { get; set; }
        public List<TopCityDTO>? TopCities { get; set; }
        public List<TopVendorDTO>? TopVendorsList { get; set; }

        public class MonthlyRevenueDTO
        {
            public string? Month { get; set; }
            public double Revenue { get; set; }
        }

        public class MonthlyBookingDTO
        {
            public string? Month { get; set; }
            public long Bookings { get; set; }
        }

        public class TopSportDTO
        {
            public string? Name { get; set; }
            public long Bookings { get; set; }
            public double Percentage { get; set; }
            public string? Color { get; set; }
        }

        public class TopCityDTO
        {
            public string? Name { get; set; }
            public long Bookings { get; set; }
            public double Percentage { get; set; }
        }

        public class TopVendorDTO
        {
            public string? Name { get; set; }
            public double Revenue { get; set; }
            public long Bookings { get; set; }
            public double Percentage { get; set; }
        }
    }
}
