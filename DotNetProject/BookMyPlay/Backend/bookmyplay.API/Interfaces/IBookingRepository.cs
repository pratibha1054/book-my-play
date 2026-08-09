using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using bookmyplay.API.Models;

namespace bookmyplay.API.Interfaces
{
    public interface IBookingRepository : IRepository<Booking>
    {
        Task<IEnumerable<Booking>> FindByUserIdAsync(long userId);
        Task<IEnumerable<Booking>> FindByVenueIdAndBookingDateAsync(long venueId, DateOnly bookingDate);
        Task<IEnumerable<Booking>> FindByVenueVendorIdAsync(long vendorId);
        Task DeleteByVenueIdAsync(long venueId);
        Task<IEnumerable<Booking>> FindAllWithAssociationsAsync();
        Task<Booking?> FindByIdWithAssociationsAsync(long id);
        Task<IEnumerable<Booking>> FindAllByIdsWithAssociationsAsync(IEnumerable<long> ids);
    }
}
