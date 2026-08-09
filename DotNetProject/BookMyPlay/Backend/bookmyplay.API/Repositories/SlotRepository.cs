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
    public class SlotRepository : RepositoryBase<Slot>, ISlotRepository
    {
        public SlotRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Slot?> FindByIdForUpdateAsync(long id)
        {
            // Execute SELECT ... FOR UPDATE in MySQL for pessimistic locking
            return await _dbSet
                .FromSqlRaw("SELECT * FROM slots WHERE Id = {0} FOR UPDATE", id)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Slot>> FindByVenueIdAsync(long venueId)
        {
            return await _dbSet.Where(s => s.VenueId == venueId).ToListAsync();
        }

        public async Task<IEnumerable<Slot>> FindByVenueIdAndSlotDateAsync(long venueId, DateOnly slotDate)
        {
            return await _dbSet.Where(s => s.VenueId == venueId && s.SlotDate == slotDate).ToListAsync();
        }

        public async Task DeleteByVenueIdAsync(long venueId)
        {
            await _dbSet.Where(s => s.VenueId == venueId).ExecuteDeleteAsync();
        }

        public async Task DeleteFutureUnbookedSlotsAsync(long venueId, DateOnly date)
        {
            await _dbSet
                .Where(s => s.VenueId == venueId && s.SlotDate >= date && !s.IsBooked)
                .ExecuteDeleteAsync();
        }
    }
}
