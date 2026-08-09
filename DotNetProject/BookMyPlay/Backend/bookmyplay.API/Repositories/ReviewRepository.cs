using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BookMyPlay.API.Data;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;
using Microsoft.EntityFrameworkCore;

namespace bookmyplay.API.Repositories
{
    public class ReviewRepository : RepositoryBase<Review>, IReviewRepository
    {
        public ReviewRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Review>> FindByVenueIdAsync(long venueId)
        {
            return await _dbSet.Where(r => r.VenueId == venueId).ToListAsync();
        }

        public async Task<IEnumerable<Review>> FindByUserIdAsync(long userId)
        {
            return await _dbSet
                .Include(r => r.Venue)
                .Where(r => r.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Review>> FindAllWithVenueAsync()
        {
            return await _dbSet
                .Include(r => r.Venue)
                .ToListAsync();
        }

        public async Task DeleteByVenueIdAsync(long venueId)
        {
            await _dbSet.Where(r => r.VenueId == venueId).ExecuteDeleteAsync();
        }

        public async Task<Review?> FindByBookingIdAsync(long bookingId)
        {
            return await _dbSet.FirstOrDefaultAsync(r => r.BookingId == bookingId);
        }

        public async Task<IEnumerable<Review>> FindByBookingIdInAsync(IEnumerable<long> bookingIds)
        {
            return await _dbSet.Where(r => r.BookingId.HasValue && bookingIds.Contains(r.BookingId.Value)).ToListAsync();
        }

        public async Task<IEnumerable<Review>> FindByVenueVendorIdAsync(long vendorId)
        {
            return await _dbSet
                .Include(r => r.Venue)
                .Where(r => r.Venue.VendorId == vendorId)
                .ToListAsync();
        }
    }
}
