using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using bookmyplay.API.Models;

namespace bookmyplay.API.Interfaces
{
    public interface ISlotService
    {
        Task<IEnumerable<Slot>> GetSlotsByVenueAsync(long venueId, DateOnly? date);
        Task GenerateSlotsForVenueAsync(Venue venue);
        Task DeleteFutureUnbookedSlotsAsync(long venueId);
    }
}
