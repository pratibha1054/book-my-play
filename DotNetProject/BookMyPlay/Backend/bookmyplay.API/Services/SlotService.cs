using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;
using Microsoft.AspNetCore.Http;

namespace bookmyplay.API.Services
{
    public class SlotService : ISlotService
    {
        private readonly ISlotRepository _slotRepository;
        private readonly IVenueRepository _venueRepository;

        public SlotService(ISlotRepository slotRepository, IVenueRepository venueRepository)
        {
            _slotRepository = slotRepository;
            _venueRepository = venueRepository;
        }

        public async Task<IEnumerable<Slot>> GetSlotsByVenueAsync(long venueId, DateOnly? date)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            if (date == null)
            {
                date = today;
            }

            var maxDate = today.AddDays(6);
            if (date.Value < today || date.Value > maxDate)
            {
                throw new BadHttpRequestException("Booking date must be within the rolling 7-day window.");
            }

            var dbSlots = (await _slotRepository.FindByVenueIdAndSlotDateAsync(venueId, date.Value)).ToList();

            if (!dbSlots.Any())
            {
                var venue = await _venueRepository.GetByIdAsync(venueId);
                if (venue == null)
                {
                    throw new Exception("Venue Not Found");
                }

                var openLocal = ParseTime(venue.OpenTime);
                var closeLocal = ParseTime(venue.CloseTime);
                var duration = venue.SlotDuration;

                // Fallbacks
                openLocal ??= new TimeOnly(7, 0);
                closeLocal ??= new TimeOnly(19, 0);
                duration ??= 60;

                await GenerateSlotsForDateAsync(venue, date.Value, openLocal.Value, closeLocal.Value, duration.Value);
                dbSlots = (await _slotRepository.FindByVenueIdAndSlotDateAsync(venueId, date.Value)).ToList();
            }

            if (date.Value == today)
            {
                var now = TimeOnly.FromDateTime(DateTime.Now);
                return dbSlots.Where(s => s.StartTime.HasValue && s.StartTime.Value > now).ToList();
            }

            return dbSlots;
        }

        public async Task GenerateSlotsForVenueAsync(Venue venue)
        {
            var openLocal = ParseTime(venue.OpenTime);
            var closeLocal = ParseTime(venue.CloseTime);

            if (openLocal == null || closeLocal == null)
            {
                throw new ArgumentException("Invalid opening or closing time format.");
            }

            if (openLocal.Value >= closeLocal.Value)
            {
                throw new ArgumentException("Opening time must be before closing time.");
            }

            var duration = venue.SlotDuration;
            if (duration == null || duration <= 0)
            {
                throw new ArgumentException("Slot duration is required and must be greater than zero.");
            }

            var totalMinutes = (closeLocal.Value - openLocal.Value).TotalMinutes;
            if (totalMinutes < duration.Value)
            {
                throw new ArgumentException("Selected slot duration does not fit within the operating hours.");
            }

            var today = DateOnly.FromDateTime(DateTime.Today);
            // Generate for the next 30 days
            for (int i = 0; i < 30; i++)
            {
                var date = today.AddDays(i);
                await GenerateSlotsForDateAsync(venue, date, openLocal.Value, closeLocal.Value, duration.Value);
            }
        }

        public async Task DeleteFutureUnbookedSlotsAsync(long venueId)
        {
            await _slotRepository.DeleteFutureUnbookedSlotsAsync(venueId, DateOnly.FromDateTime(DateTime.Today));
        }

        private async Task GenerateSlotsForDateAsync(Venue venue, DateOnly date, TimeOnly openLocal, TimeOnly closeLocal, int duration)
        {
            var existing = (await _slotRepository.FindByVenueIdAndSlotDateAsync(venue.Id, date)).ToList();

            var current = openLocal;
            while (current < closeLocal)
            {
                var next = current.AddMinutes(duration);
                if (next > closeLocal || next <= current)
                {
                    break;
                }

                var finalCurrent = current;
                var finalNext = next;

                // Check overlap
                bool hasOverlap = existing.Any(s =>
                {
                    if (!s.StartTime.HasValue || !s.EndTime.HasValue) return false;
                    var sStart = s.StartTime.Value;
                    var sEnd = s.EndTime.Value;
                    return sStart < finalNext && finalCurrent < sEnd;
                });

                if (!hasOverlap)
                {
                    var slot = new Slot
                    {
                        VenueId = venue.Id,
                        SlotDate = date,
                        StartTime = current,
                        EndTime = next,
                        IsBooked = false
                    };
                    await _slotRepository.AddAsync(slot);
                }

                current = next;
            }
        }

        private TimeOnly? ParseTime(string? timeStr)
        {
            if (string.IsNullOrWhiteSpace(timeStr))
            {
                return null;
            }
            timeStr = timeStr.Trim().ToUpper();
            try
            {
                if (timeStr.Contains("AM") || timeStr.Contains("PM"))
                {
                    if (!timeStr.Contains(" AM") && !timeStr.Contains(" PM"))
                    {
                        timeStr = timeStr.Replace("AM", " AM").Replace("PM", " PM");
                    }
                    return TimeOnly.ParseExact(timeStr, "h:mm tt", System.Globalization.CultureInfo.InvariantCulture);
                }
                else
                {
                    return TimeOnly.Parse(timeStr);
                }
            }
            catch (Exception)
            {
                try
                {
                    // Fallback for hh:mm tt (like 07:00 AM)
                    return TimeOnly.ParseExact(timeStr, "hh:mm tt", System.Globalization.CultureInfo.InvariantCulture);
                }
                catch (Exception)
                {
                    try
                    {
                        // Fallback for h:m tt (like 7:0 AM)
                        return TimeOnly.ParseExact(timeStr, "h:m tt", System.Globalization.CultureInfo.InvariantCulture);
                    }
                    catch (Exception)
                    {
                        return null;
                    }
                }
            }
        }
    }
}
