using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using bookmyplay.API.Models;

namespace bookmyplay.API.Interfaces
{
    public interface ISlotRepository : IRepository<Slot>
    {
        Task<Slot?> FindByIdForUpdateAsync(long id);
        Task<IEnumerable<Slot>> FindByVenueIdAsync(long venueId);
        Task<IEnumerable<Slot>> FindByVenueIdAndSlotDateAsync(long venueId, DateOnly slotDate);
        Task DeleteByVenueIdAsync(long venueId);
        Task DeleteFutureUnbookedSlotsAsync(long venueId, DateOnly date);
    }
}
