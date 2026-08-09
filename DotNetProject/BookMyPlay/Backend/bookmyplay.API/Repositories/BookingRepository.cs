using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BookMyPlay.API.Data;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;
using Microsoft.EntityFrameworkCore;

namespace bookmyplay.API.Repositories
{
    public class BookingRepository : RepositoryBase<Booking>, IBookingRepository
    {
        public BookingRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Booking>> FindByUserIdAsync(long userId)
        {
            return await _dbSet
                .Include(b => b.User)
                .Include(b => b.Venue)
                    .ThenInclude(v => v.Category)
                .Include(b => b.Slot)
                .Where(b => b.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> FindByVenueIdAndBookingDateAsync(long venueId, DateOnly bookingDate)
        {
            return await _dbSet
                .Where(b => b.VenueId == venueId && b.BookingDate == bookingDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> FindByVenueVendorIdAsync(long vendorId)
        {
            return await _dbSet
                .Include(b => b.User)
                .Include(b => b.Venue)
                    .ThenInclude(v => v.Category)
                .Include(b => b.Slot)
                .Where(b => b.Venue.VendorId == vendorId)
                .ToListAsync();
        }

        public async Task DeleteByVenueIdAsync(long venueId)
        {
            await _dbSet.Where(b => b.VenueId == venueId).ExecuteDeleteAsync();
        }

        public async Task<IEnumerable<Booking>> FindAllWithAssociationsAsync()
        {
            return await _dbSet
                .Include(b => b.User)
                .Include(b => b.Venue)
                    .ThenInclude(v => v.Category)
                .Include(b => b.Slot)
                .ToListAsync();
        }

        public async Task<Booking?> FindByIdWithAssociationsAsync(long id)
        {
            return await _dbSet
                .Include(b => b.User)
                .Include(b => b.Venue)
                    .ThenInclude(v => v.Category)
                .Include(b => b.Slot)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<Booking>> FindAllByIdsWithAssociationsAsync(IEnumerable<long> ids)
        {
            return await _dbSet
                .Include(b => b.User)
                .Include(b => b.Venue)
                    .ThenInclude(v => v.Category)
                .Include(b => b.Slot)
                .Where(b => ids.Contains(b.Id))
                .ToListAsync();
        }
    }
}
