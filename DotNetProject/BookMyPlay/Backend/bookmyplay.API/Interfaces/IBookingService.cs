using System.Collections.Generic;
using System.Threading.Tasks;
using bookmyplay.API.DTOs;

namespace bookmyplay.API.Interfaces
{
    public interface IBookingService
    {
        Task<BookingResponse> CreateBookingAsync(CreateBookingRequest request);
        Task<IEnumerable<BookingResponse>> GetBookingsByUserAsync(long userId);
        Task<string> CancelBookingAsync(long bookingId);
        Task<BookingResponse> GetBookingByIdAsync(long bookingId);
        Task<string> RescheduleBookingAsync(long bookingId, long newSlotId);
        Task<IEnumerable<BookingResponse>> GetBookingsByVendorAsync(long vendorId);
    }
}
