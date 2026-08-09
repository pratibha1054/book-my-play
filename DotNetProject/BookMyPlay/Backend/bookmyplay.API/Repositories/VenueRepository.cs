using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BookMyPlay.API.Data;
using bookmyplay.API.DTOs;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;
using Microsoft.EntityFrameworkCore;

namespace bookmyplay.API.Repositories
{
    public class VenueRepository : RepositoryBase<Venue>, IVenueRepository
    {
        public VenueRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Venue>> FindByVendorIdAsync(long vendorId)
        {
            return await _dbSet
                .Include(v => v.Category)
                .Include(v => v.Images)
                .Where(v => v.VendorId == vendorId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Venue>> SearchVenuesAsync(VenueSearchDTO searchDTO)
        {
            var query = _dbSet
                .Include(v => v.Category)
                .Include(v => v.Images)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchDTO.VenueName))
            {
                var venueNameLower = searchDTO.VenueName.ToLower();
                query = query.Where(v => v.VenueName.ToLower().Contains(venueNameLower));
            }

            if (!string.IsNullOrWhiteSpace(searchDTO.City))
            {
                var cityLower = searchDTO.City.ToLower();
                query = query.Where(v => v.City.ToLower() == cityLower);
            }

            if (searchDTO.CategoryId.HasValue)
            {
                query = query.Where(v => v.CategoryId == searchDTO.CategoryId.Value);
            }

            if (searchDTO.MinPrice.HasValue)
            {
                query = query.Where(v => v.PricePerHour >= searchDTO.MinPrice.Value);
            }

            if (searchDTO.MaxPrice.HasValue)
            {
                query = query.Where(v => v.PricePerHour <= searchDTO.MaxPrice.Value);
            }

            if (searchDTO.Rating.HasValue)
            {
                // Filter by rating: average review rating >= selected
                query = query.Where(v => _context.Reviews.Where(r => r.VenueId == v.Id).Average(r => (double?)r.Rating) >= searchDTO.Rating.Value);
            }

            if (searchDTO.Available.HasValue && searchDTO.Available.Value)
            {
                // has at least one slot where IsBooked is false
                query = query.Where(v => _context.Slots.Any(s => s.VenueId == v.Id && !s.IsBooked));
            }

            // Status is APPROVED or null
            query = query.Where(v => v.Status == "APPROVED" || v.Status == null);

            return await query.ToListAsync();
        }
    }
}
