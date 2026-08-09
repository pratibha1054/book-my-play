using System.Collections.Generic;
using System.Threading.Tasks;
using bookmyplay.API.Models;

namespace bookmyplay.API.Interfaces
{
    public interface IReviewRepository : IRepository<Review>
    {
        Task<IEnumerable<Review>> FindByVenueIdAsync(long venueId);
        Task<IEnumerable<Review>> FindByUserIdAsync(long userId);
        Task<IEnumerable<Review>> FindAllWithVenueAsync();
        Task DeleteByVenueIdAsync(long venueId);
        Task<Review?> FindByBookingIdAsync(long bookingId);
        Task<IEnumerable<Review>> FindByBookingIdInAsync(IEnumerable<long> bookingIds);
        Task<IEnumerable<Review>> FindByVenueVendorIdAsync(long vendorId);
    }
}
