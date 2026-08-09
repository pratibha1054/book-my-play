using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using bookmyplay.API.DTOs;
using bookmyplay.API.Helpers;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;
using Microsoft.AspNetCore.Http;

namespace bookmyplay.API.Services
{
    public class VenueService : IVenueService
    {
        private readonly IVenueRepository _venueRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IVendorSubscriptionRepository _subscriptionRepository;
        private readonly ISlotService _slotService;

        public VenueService(
            IVenueRepository venueRepository,
            ICategoryRepository categoryRepository,
            IVendorSubscriptionRepository subscriptionRepository,
            ISlotService slotService)
        {
            _venueRepository = venueRepository;
            _categoryRepository = categoryRepository;
            _subscriptionRepository = subscriptionRepository;
            _slotService = slotService;
        }

        public async Task<string> AddVenueAsync(AddVenueRequest request, IFormFile[] images, int coverIndex)
        {
            if (!await IsSubscriptionActiveAsync(request.VendorId ?? 0))
            {
                throw new Exception("Your free trial has expired. Purchase a subscription plan to continue publishing your venues.");
            }

            var category = await _categoryRepository.GetByIdAsync(request.CategoryId ?? 0);
            if (category == null)
            {
                throw new Exception("Category Not Found");
            }

            var venue = new Venue
            {
                VendorId = request.VendorId,
                VenueName = request.VenueName,
                CategoryId = request.CategoryId ?? 0,
                Category = category,
                City = request.City,
                Address = request.Address,
                Description = request.Description,
                PricePerHour = request.PricePerHour,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                State = request.State,
                Country = request.Country,
                PostalCode = request.PostalCode,
                OpenTime = request.OpenTime,
                CloseTime = request.CloseTime,
                SlotDuration = request.SlotDuration,
                Status = request.Status ?? "PENDING",
                Tag = "NEW",
                AverageRating = 0.0,
                TotalReviews = 0
            };

            // Save venue first to generate ID
            await _venueRepository.AddAsync(venue);

            // Generate slots
            await _slotService.GenerateSlotsForVenueAsync(venue);

            var venueImages = new List<VenueImage>();
            string? coverPath = null;

            if (images != null && images.Length > 0)
            {
                string uploadDirPath = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "venues");
                if (!Directory.Exists(uploadDirPath))
                {
                    Directory.CreateDirectory(uploadDirPath);
                }

                for (int i = 0; i < images.Length; i++)
                {
                    var file = images[i];
                    if (file == null || file.Length == 0)
                    {
                        continue;
                    }

                    try
                    {
                        string originalFilename = file.FileName;
                        string extension = Path.GetExtension(originalFilename);
                        string filename = $"{Guid.NewGuid()}{extension}";
                        string destinationPath = Path.Combine(uploadDirPath, filename);

                        using (var stream = new FileStream(destinationPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        string imagePath = "/uploads/venues/" + filename;
                        bool isCover = (i == coverIndex);

                        if (isCover)
                        {
                            coverPath = imagePath;
                        }

                        var venueImage = new VenueImage
                        {
                            VenueId = venue.Id,
                            ImagePath = imagePath,
                            IsCover = isCover
                        };

                        venueImages.Add(venueImage);
                    }
                    catch (Exception e)
                    {
                        throw new Exception("Failed to save image: " + e.Message);
                    }
                }
            }

            if (coverPath == null && venueImages.Any())
            {
                venueImages[0].IsCover = true;
                coverPath = venueImages[0].ImagePath;
            }

            venue.Images = venueImages;
            venue.ImageUrl = coverPath;

            await _venueRepository.UpdateAsync(venue);

            return "Venue Added Successfully";
        }

        public async Task<IEnumerable<Venue>> GetAllVenuesAsync()
        {
            var venues = (await _venueRepository.GetAllAsync()).ToList();
            var activeVenues = new List<Venue>();
            foreach (var v in venues)
            {
                if (await IsSubscriptionActiveAsync(v.VendorId ?? 0))
                {
                    activeVenues.Add(v);
                }
            }
            return activeVenues;
        }

        public async Task<IEnumerable<Venue>> GetVendorVenuesAsync(long vendorId)
        {
            return await _venueRepository.FindByVendorIdAsync(vendorId);
        }

        public async Task<Venue> GetVenueByIdAsync(long id)
        {
            var venue = await _venueRepository.GetByIdAsync(id);
            if (venue == null)
            {
                throw new Exception("Venue Not Found");
            }
            return venue;
        }

        public async Task<PagedResult<Venue>> SearchVenuesAsync(VenueSearchDTO searchDTO, int page, int size)
        {
            var allMatching = await _venueRepository.SearchVenuesAsync(searchDTO);
            var filtered = new List<Venue>();
            foreach (var v in allMatching)
            {
                if (await IsSubscriptionActiveAsync(v.VendorId ?? 0))
                {
                    filtered.Add(v);
                }
            }

            int start = page * size;
            int end = Math.Min((start + size), filtered.Count);

            if (start > filtered.Count)
            {
                return new PagedResult<Venue>(new List<Venue>(), page, size, filtered.Count);
            }

            var paginated = filtered.GetRange(start, end - start);
            return new PagedResult<Venue>(paginated, page, size, filtered.Count);
        }

        public async Task<string> UpdateVenueAsync(long id, AddVenueRequest request)
        {
            if (!await IsSubscriptionActiveAsync(request.VendorId ?? 0))
            {
                throw new Exception("Your free trial has expired. Purchase a subscription plan to continue publishing your venues.");
            }

            var venue = await _venueRepository.GetByIdAsync(id);
            if (venue == null)
            {
                throw new Exception("Venue Not Found");
            }

            var category = await _categoryRepository.GetByIdAsync(request.CategoryId ?? 0);
            if (category == null)
            {
                throw new Exception("Category Not Found");
            }

            // Check if timing or slot duration has changed
            bool timingOrDurationChanged = (venue.OpenTime == null || !venue.OpenTime.Equals(request.OpenTime, StringComparison.OrdinalIgnoreCase))
                || (venue.CloseTime == null || !venue.CloseTime.Equals(request.CloseTime, StringComparison.OrdinalIgnoreCase))
                || (venue.SlotDuration == null && request.SlotDuration != null)
                || (venue.SlotDuration != null && !venue.SlotDuration.Equals(request.SlotDuration));

            venue.VenueName = request.VenueName;
            venue.CategoryId = request.CategoryId ?? venue.CategoryId;
            venue.Category = category;
            venue.City = request.City;
            venue.Address = request.Address;
            venue.Description = request.Description;
            venue.PricePerHour = request.PricePerHour;
            if (request.ImageUrl != null)
            {
                venue.ImageUrl = request.ImageUrl;
            }
            venue.Latitude = request.Latitude;
            venue.Longitude = request.Longitude;
            venue.State = request.State;
            venue.Country = request.Country;
            venue.PostalCode = request.PostalCode;
            venue.OpenTime = request.OpenTime;
            venue.CloseTime = request.CloseTime;
            venue.SlotDuration = request.SlotDuration;
            if (request.Status != null)
            {
                venue.Status = request.Status;
            }

            await _venueRepository.UpdateAsync(venue);

            if (timingOrDurationChanged)
            {
                // Delete only future unbooked slots
                await _slotService.DeleteFutureUnbookedSlotsAsync(id);
                // Generate new slots
                await _slotService.GenerateSlotsForVenueAsync(venue);
            }

            return "Venue Updated Successfully";
        }

        public async Task<string> DeleteVenueAsync(long id)
        {
            var exists = await _venueRepository.ExistsAsync(id);
            if (!exists)
            {
                throw new Exception("Venue Not Found");
            }

            var venue = await _venueRepository.GetByIdAsync(id);
            if (venue != null)
            {
                await _venueRepository.DeleteAsync(venue);
            }

            return "Venue Deleted Successfully";
        }

        private async Task<bool> IsSubscriptionActiveAsync(long vendorId)
        {
            var subs = await _subscriptionRepository.FindByVendorIdAsync(vendorId);
            var today = DateOnly.FromDateTime(DateTime.Today);
            return subs.Any(s => "ACTIVE".Equals(s.Status, StringComparison.OrdinalIgnoreCase)
                                 && s.ExpiryDate.HasValue
                                 && s.ExpiryDate.Value >= today);
        }
    }
}
