using System;
using System.Linq;
using System.Threading.Tasks;
using bookmyplay.API.DTOs;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;

namespace bookmyplay.API.Services
{
    public class VendorService : IVendorService
    {
        private readonly IVenueRepository _venueRepository;
        private readonly IBookingRepository _bookingRepository;

        public VendorService(IVenueRepository venueRepository, IBookingRepository bookingRepository)
        {
            _venueRepository = venueRepository;
            _bookingRepository = bookingRepository;
        }

        public async Task<VendorStatsResponse> GetVendorStatsAsync(long vendorId)
        {
            // Count venues belonging to vendor
            var venues = await _venueRepository.FindByVendorIdAsync(vendorId);
            long totalVenues = venues.Count();

            // Get bookings for vendor's venues
            var bookings = (await _bookingRepository.FindByVenueVendorIdAsync(vendorId)).ToList();
            long totalBookings = bookings.Count;

            // Sum earnings where status is CONFIRMED or COMPLETED
            double totalEarnings = bookings
                .Where(b => b.BookingStatus == BookingStatus.CONFIRMED || b.BookingStatus == BookingStatus.COMPLETED)
                .Sum(b => b.TotalPrice ?? 0.0);

            // Count upcoming bookings (status CONFIRMED or COMPLETED, and date >= today)
            var today = DateOnly.FromDateTime(DateTime.Today);
            long upcomingBookings = bookings
                .Where(b => (b.BookingStatus == BookingStatus.CONFIRMED || b.BookingStatus == BookingStatus.COMPLETED)
                            && b.BookingDate.HasValue && b.BookingDate.Value >= today)
                .Count();

            return new VendorStatsResponse
            {
                TotalVenues = totalVenues,
                TotalBookings = totalBookings,
                TotalEarnings = totalEarnings,
                UpcomingBookings = upcomingBookings
            };
        }
    }
}
