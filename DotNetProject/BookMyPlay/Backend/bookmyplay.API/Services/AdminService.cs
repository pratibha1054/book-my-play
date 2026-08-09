using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using bookmyplay.API.DTOs;
using bookmyplay.API.Helpers;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;

namespace bookmyplay.API.Services
{
    public class AdminService : IAdminService
    {
        private readonly IUserRepository _userRepository;
        private readonly IVenueRepository _venueRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IReviewRepository _reviewRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IVendorSubscriptionRepository _subscriptionRepository;
        private readonly ISlotRepository _slotRepository;
        private readonly IPasswordEncoder _passwordEncoder;

        public AdminService(
            IUserRepository userRepository,
            IVenueRepository venueRepository,
            IBookingRepository bookingRepository,
            IReviewRepository reviewRepository,
            ICategoryRepository categoryRepository,
            IPaymentRepository paymentRepository,
            IVendorSubscriptionRepository subscriptionRepository,
            ISlotRepository slotRepository,
            IPasswordEncoder passwordEncoder)
        {
            _userRepository = userRepository;
            _venueRepository = venueRepository;
            _bookingRepository = bookingRepository;
            _reviewRepository = reviewRepository;
            _categoryRepository = categoryRepository;
            _paymentRepository = paymentRepository;
            _subscriptionRepository = subscriptionRepository;
            _slotRepository = slotRepository;
            _passwordEncoder = passwordEncoder;
        }

        public async Task<AdminDashboardResponse> GetDashboardAsync()
        {
            var allUsers = (await _userRepository.GetAllAsync()).ToList();
            long totalUsers = allUsers.Count(u => "USER".Equals(u.Role, StringComparison.OrdinalIgnoreCase));
            long totalVendors = allUsers.Count(u => "VENDOR".Equals(u.Role, StringComparison.OrdinalIgnoreCase));

            var subs = (await _subscriptionRepository.GetAllAsync()).ToList();
            var today = DateOnly.FromDateTime(DateTime.Today);

            long activeVendors = allUsers
                .Where(u => "VENDOR".Equals(u.Role, StringComparison.OrdinalIgnoreCase))
                .Count(u => subs
                    .Where(s => s.VendorId == u.Id && "APPROVED".Equals(s.PaymentStatus, StringComparison.OrdinalIgnoreCase))
                    .Any(s => s.ExpiryDate.HasValue && s.ExpiryDate.Value >= today));

            long expiredVendors = totalVendors - activeVendors;

            long totalVenues = (await _venueRepository.GetAllAsync()).Count();

            // Fetch all bookings with associations once to prevent LazyInitializationException and N+1 query issue
            var bookings = (await _bookingRepository.FindAllWithAssociationsAsync()).ToList();
            long totalBookings = bookings.Count;

            long todaysBookings = bookings.Count(b => b.BookingDate.HasValue && b.BookingDate.Value == today);

            double generalRevenue = bookings
                .Where(b => b.BookingStatus != BookingStatus.CANCELLED)
                .Sum(b => b.TotalPrice ?? 0.0);

            double subRevenue = subs
                .Where(s => "APPROVED".Equals(s.PaymentStatus, StringComparison.OrdinalIgnoreCase))
                .Sum(s => s.Amount ?? 0.0);

            long pendingPayments = subs.Count(s => "PENDING".Equals(s.PaymentStatus, StringComparison.OrdinalIgnoreCase));

            long pendingVenueApprovals = (await _venueRepository.GetAllAsync())
                .Count(v => "PENDING".Equals(v.Status, StringComparison.OrdinalIgnoreCase) || v.Status == null);

            long monthlyBookings = bookings.Count(b => b.BookingDate.HasValue 
                && b.BookingDate.Value.Month == today.Month 
                && b.BookingDate.Value.Year == today.Year);

            double platformCommission = 0.10 * generalRevenue;
            double platformRevenue = subRevenue + platformCommission;

            long totalReviews = (await _reviewRepository.GetAllAsync()).Count();

            // 1. Calculate Monthly Platform Revenue and Booking Volume (Last 6 Months)
            var last6Months = new List<DateOnly>();
            for (int i = 5; i >= 0; i--)
            {
                last6Months.Add(today.AddMonths(-i));
            }

            var monthlyRevenueList = new List<AdminDashboardResponse.MonthlyRevenueDTO>();
            var monthlyBookingList = new List<AdminDashboardResponse.MonthlyBookingDTO>();

            foreach (var m in last6Months)
            {
                string monthName = m.ToString("MMM");

                double commission = bookings
                    .Where(b => b.BookingDate.HasValue 
                        && b.BookingDate.Value.Month == m.Month 
                        && b.BookingDate.Value.Year == m.Year)
                    .Where(b => b.BookingStatus != BookingStatus.CANCELLED)
                    .Sum(b => (b.TotalPrice ?? 0.0) * 0.10);

                double subAmt = subs
                    .Where(s => "APPROVED".Equals(s.PaymentStatus, StringComparison.OrdinalIgnoreCase))
                    .Where(s => s.PaymentDate.HasValue 
                        && s.PaymentDate.Value.Month == m.Month 
                        && s.PaymentDate.Value.Year == m.Year)
                    .Sum(s => s.Amount ?? 0.0);

                double totalPlatformRev = commission + subAmt;
                monthlyRevenueList.Add(new AdminDashboardResponse.MonthlyRevenueDTO
                {
                    Month = monthName,
                    Revenue = totalPlatformRev
                });

                long bookingCount = bookings
                    .Where(b => b.BookingDate.HasValue 
                        && b.BookingDate.Value.Month == m.Month 
                        && b.BookingDate.Value.Year == m.Year)
                    .Count(b => b.BookingStatus != BookingStatus.CANCELLED);
                
                monthlyBookingList.Add(new AdminDashboardResponse.MonthlyBookingDTO
                {
                    Month = monthName,
                    Bookings = bookingCount
                });
            }

            // 2. Most Booked Sports
            var sportBookingsMap = bookings
                .Where(b => b.Venue != null && b.Venue.Category != null && b.BookingStatus != BookingStatus.CANCELLED)
                .GroupBy(b => b.Venue.Category.CategoryName)
                .ToDictionary(g => g.Key ?? "Unknown", g => (long)g.Count());

            long totalBookingsFiltered = sportBookingsMap.Values.Sum();
            var topSports = sportBookingsMap
                .OrderByDescending(entry => entry.Value)
                .Select(entry =>
                {
                    double percentage = totalBookingsFiltered > 0 ? (entry.Value * 100.0) / totalBookingsFiltered : 0.0;
                    return new AdminDashboardResponse.TopSportDTO
                    {
                        Name = entry.Key,
                        Bookings = entry.Value,
                        Percentage = Math.Round(percentage * 10.0) / 10.0
                    };
                })
                .ToList();

            string[] sportColors = { "#4f46e5", "#10b981", "#f59e0b", "#06b6d4" };
            for (int i = 0; i < topSports.Count; i++)
            {
                topSports[i].Color = sportColors[i % sportColors.Length];
            }

            // 3. Top Performing Cities
            var cityBookingsMap = bookings
                .Where(b => b.Venue != null && b.Venue.City != null && b.BookingStatus == BookingStatus.CONFIRMED)
                .GroupBy(b => b.Venue.City)
                .ToDictionary(g => g.Key ?? "Unknown", g => (long)g.Count());

            long totalConfirmedBookings = cityBookingsMap.Values.Sum();
            var topCitiesList = cityBookingsMap
                .OrderByDescending(entry => entry.Value)
                .Select(entry =>
                {
                    double percentage = totalConfirmedBookings > 0 ? (entry.Value * 100.0) / totalConfirmedBookings : 0.0;
                    return new AdminDashboardResponse.TopCityDTO
                    {
                        Name = entry.Key,
                        Bookings = entry.Value,
                        Percentage = Math.Round(percentage * 10.0) / 10.0
                    };
                })
                .ToList();

            // 4. Top Vendors by Revenue
            var bookingsByVendor = bookings
                .Where(b => b.Venue != null && b.Venue.VendorId.HasValue && b.BookingStatus != BookingStatus.CANCELLED)
                .GroupBy(b => b.Venue.VendorId!.Value)
                .ToDictionary(g => g.Key, g => g.ToList());

            var vendorNameMap = allUsers
                .Where(u => "VENDOR".Equals(u.Role, StringComparison.OrdinalIgnoreCase))
                .ToDictionary(u => u.Id, u => u.FullName ?? string.Empty);

            var topVendorsList = bookingsByVendor.Select(entry =>
                {
                    long vendorId = entry.Key;
                    var vendorBookingsList = entry.Value;
                    double revenue = vendorBookingsList.Sum(b => b.TotalPrice ?? 0.0);
                    vendorNameMap.TryGetValue(vendorId, out var vendorName);
                    vendorName ??= "Unknown Vendor";

                    return new AdminDashboardResponse.TopVendorDTO
                    {
                        Name = vendorName,
                        Bookings = vendorBookingsList.Count,
                        Revenue = revenue
                    };
                })
                .OrderByDescending(v => v.Revenue)
                .ToList();

            double maxRevenue = topVendorsList.Any() ? topVendorsList.Max(v => v.Revenue) : 0.0;
            foreach (var vendor in topVendorsList)
            {
                double percentage = maxRevenue > 0 ? (vendor.Revenue * 100.0) / maxRevenue : 0.0;
                vendor.Percentage = Math.Round(percentage * 10.0) / 10.0;
            }

            return new AdminDashboardResponse
            {
                TotalUsers = totalUsers,
                TotalVendors = totalVendors,
                ActiveVendors = activeVendors,
                ExpiredVendors = expiredVendors,
                TotalVenues = totalVenues,
                TotalBookings = totalBookings,
                TodaysBookings = todaysBookings,
                MonthlyBookings = monthlyBookings,
                PendingVenueApprovals = pendingVenueApprovals,
                TotalRevenue = generalRevenue + subRevenue,
                SubscriptionRevenue = subRevenue,
                PlatformRevenue = platformRevenue,
                PendingPayments = pendingPayments,
                TotalReviews = totalReviews,
                MonthlyRevenue = monthlyRevenueList,
                MonthlyBookingsOverTime = monthlyBookingList,
                TopSports = topSports,
                TopCities = topCitiesList,
                TopVendorsList = topVendorsList
            };
        }

        // Authentication
        public async Task<LoginResponse> LoginAdminAsync(LoginRequest request)
        {
            var user = await _userRepository.FindByEmailAsync(request.Email ?? string.Empty);
            if (user == null)
            {
                throw new Exception("Invalid Admin Credentials");
            }

            if (!"ADMIN".Equals(user.Role, StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception("Access Denied: Not an Admin");
            }

            if (!_passwordEncoder.Matches(request.Password ?? string.Empty, user.Password))
            {
                throw new Exception("Invalid Admin Password");
            }

            return new LoginResponse
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role,
                ProfilePicture = user.ProfilePicture,
                Address = user.Address,
                City = user.City
            };
        }

        // User Management
        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _userRepository.FindByRoleAsync("USER");
        }

        public async Task<User> GetUserByIdAsync(long id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            return user;
        }

        public async Task<User> UpdateUserAsync(long id, User request)
        {
            var user = await GetUserByIdAsync(id);
            user.FullName = request.FullName;
            user.Phone = request.Phone;
            user.Email = request.Email;
            await _userRepository.UpdateAsync(user);
            return user;
        }

        public async Task DeleteUserAsync(long id)
        {
            var user = await GetUserByIdAsync(id);
            await _userRepository.DeleteAsync(user);
        }

        // Vendor Management
        public async Task<IEnumerable<User>> GetAllVendorsAsync()
        {
            return await _userRepository.FindByRoleAsync("VENDOR");
        }

        public async Task<User> GetVendorByIdAsync(long id)
        {
            var vendor = await _userRepository.GetByIdAsync(id);
            if (vendor == null)
            {
                throw new Exception("Vendor not found");
            }
            return vendor;
        }

        public async Task<User> UpdateVendorAsync(long id, User request)
        {
            var vendor = await GetVendorByIdAsync(id);
            vendor.FullName = request.FullName;
            vendor.Phone = request.Phone;
            vendor.Email = request.Email;
            await _userRepository.UpdateAsync(vendor);
            return vendor;
        }

        public async Task DeleteVendorAsync(long id)
        {
            var vendor = await GetVendorByIdAsync(id);
            await _userRepository.DeleteAsync(vendor);
        }

        // Venue Management
        public async Task<IEnumerable<Venue>> GetAllVenuesAsync()
        {
            return await _venueRepository.GetAllAsync();
        }

        public async Task<Venue> GetVenueByIdAsync(long id)
        {
            var venue = await _venueRepository.GetByIdAsync(id);
            if (venue == null)
            {
                throw new Exception("Venue not found");
            }
            return venue;
        }

        public async Task<Venue> UpdateVenueAsync(long id, Venue request)
        {
            var venue = await GetVenueByIdAsync(id);
            venue.VenueName = request.VenueName;
            venue.City = request.City;
            venue.Address = request.Address;
            venue.Description = request.Description;
            venue.PricePerHour = request.PricePerHour;
            await _venueRepository.UpdateAsync(venue);
            return venue;
        }

        public async Task DeleteVenueAsync(long id)
        {
            await _reviewRepository.DeleteByVenueIdAsync(id);
            await _slotRepository.DeleteByVenueIdAsync(id);
            await _bookingRepository.DeleteByVenueIdAsync(id);
            var venue = await GetVenueByIdAsync(id);
            await _venueRepository.DeleteAsync(venue);
        }

        // Category Management
        public async Task<Category> CreateCategoryAsync(Category category)
        {
            await _categoryRepository.AddAsync(category);
            return category;
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _categoryRepository.GetAllAsync();
        }

        public async Task<Category> UpdateCategoryAsync(long id, Category request)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                throw new Exception("Category not found");
            }
            category.CategoryName = request.CategoryName;
            category.Description = request.Description;
            await _categoryRepository.UpdateAsync(category);
            return category;
        }

        public async Task DeleteCategoryAsync(long id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category != null)
            {
                await _categoryRepository.DeleteAsync(category);
            }
        }

        // Booking Management
        public async Task<IEnumerable<BookingResponse>> GetAllBookingsAsync()
        {
            var bookings = (await _bookingRepository.FindAllWithAssociationsAsync()).ToList();

            var vendors = await _userRepository.FindByRoleAsync("VENDOR");
            var vendorMap = vendors.ToDictionary(v => v.Id, v => v.FullName);

            var payments = (await _paymentRepository.GetAllAsync()).ToList();
            var paymentsByBookingId = payments.GroupBy(p => p.BookingId).ToDictionary(g => g.Key, g => g.ToList());

            return bookings.Select(b => MapToBookingResponse(b, vendorMap, paymentsByBookingId)).ToList();
        }

        public async Task<BookingResponse> GetBookingByIdAsync(long id)
        {
            var booking = await _bookingRepository.FindByIdWithAssociationsAsync(id);
            if (booking == null)
            {
                throw new Exception("Booking not found");
            }
            return await MapToBookingResponseAsync(booking);
        }

        private async Task<BookingResponse> MapToBookingResponseAsync(Booking booking)
        {
            var vendorMap = new Dictionary<long, string>();
            if (booking.Venue != null && booking.Venue.VendorId.HasValue)
            {
                var vendor = await _userRepository.GetByIdAsync(booking.Venue.VendorId.Value);
                if (vendor != null)
                {
                    vendorMap[vendor.Id] = vendor.FullName;
                }
            }
            var payments = (await _paymentRepository.FindByBookingIdAsync(booking.Id)).ToList();
            var paymentsMap = new Dictionary<long, List<Payment>> { { booking.Id, payments } };
            return MapToBookingResponse(booking, vendorMap, paymentsMap);
        }

        private BookingResponse MapToBookingResponse(
            Booking booking,
            Dictionary<long, string> vendorMap,
            Dictionary<long, List<Payment>> paymentsByBookingId)
        {
            string customerName = "N/A";
            string customerEmail = "N/A";
            string customerPhone = "N/A";
            if (booking.User != null)
            {
                customerName = booking.User.FullName;
                customerEmail = booking.User.Email;
                customerPhone = booking.User.Phone;
            }

            long? vendorId = null;
            string vendorName = "N/A";
            if (booking.Venue != null)
            {
                vendorId = booking.Venue.VendorId;
                if (vendorId.HasValue)
                {
                    vendorMap.TryGetValue(vendorId.Value, out var val);
                    vendorName = val ?? "N/A";
                }
            }

            string paymentStatus = "PENDING";
            string transactionId = "N/A";
            if (paymentsByBookingId.TryGetValue(booking.Id, out var payments) && payments.Any())
            {
                var p = payments[0];
                paymentStatus = p.PaymentStatus;
                transactionId = p.TransactionId ?? "N/A";
            }

            return new BookingResponse
            {
                Id = booking.Id,
                UserId = booking.User != null ? booking.User.Id : null,
                UserName = customerName,
                CustomerName = customerName,
                CustomerEmail = customerEmail,
                CustomerPhone = customerPhone,
                VenueId = booking.Venue != null ? booking.Venue.Id : null,
                VenueName = booking.Venue != null ? booking.Venue.VenueName : null,
                City = booking.Venue != null ? booking.Venue.City : null,
                ImageUrl = booking.Venue != null ? booking.Venue.ImageUrl : null,
                CategoryName = (booking.Venue != null && booking.Venue.Category != null)
                    ? booking.Venue.Category.CategoryName
                    : null,
                SlotId = booking.Slot != null ? booking.Slot.Id : null,
                BookingDate = booking.BookingDate,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime,
                TotalPrice = booking.TotalPrice,
                BookingStatus = booking.BookingStatus.ToString(),
                CreatedAt = booking.CreatedAt,
                VendorId = vendorId,
                VendorName = vendorName,
                PaymentStatus = paymentStatus,
                TransactionId = transactionId
            };
        }

        public async Task DeleteBookingAsync(long id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null)
            {
                throw new Exception("Booking not found");
            }
            if (booking.SlotId.HasValue)
            {
                var slot = await _slotRepository.GetByIdAsync(booking.SlotId.Value);
                if (slot != null)
                {
                    slot.IsBooked = false;
                    await _slotRepository.UpdateAsync(slot);
                }
            }
            await _bookingRepository.DeleteAsync(booking);
        }

        // Payment Management
        public async Task<IEnumerable<Payment>> GetAllPaymentsAsync()
        {
            var payments = (await _paymentRepository.GetAllAsync()).ToList();
            var bookingIds = payments.Select(p => p.BookingId).Distinct().ToList();

            var bookingsMap = new Dictionary<long, Booking>();
            var vendorNameMap = new Dictionary<long, string>();

            if (bookingIds.Any())
            {
                var assocBookings = await _bookingRepository.FindAllByIdsWithAssociationsAsync(bookingIds);
                foreach (var b in assocBookings)
                {
                    bookingsMap[b.Id] = b;
                }

                var vendorIds = bookingsMap.Values
                    .Where(b => b.Venue != null && b.Venue.VendorId.HasValue)
                    .Select(b => b.Venue.VendorId!.Value)
                    .Distinct()
                    .ToList();

                if (vendorIds.Any())
                {
                    foreach (var vid in vendorIds)
                    {
                        var vendor = await _userRepository.GetByIdAsync(vid);
                        if (vendor != null)
                        {
                            vendorNameMap[vendor.Id] = vendor.FullName;
                        }
                    }
                }
            }

            foreach (var p in payments)
            {
                if (bookingsMap.TryGetValue(p.BookingId, out var b))
                {
                    if (b.User != null)
                    {
                        p.CustomerName = b.User.FullName;
                    }
                    if (b.Venue != null)
                    {
                        p.VenueName = b.Venue.VenueName;
                        if (b.Venue.VendorId.HasValue && vendorNameMap.TryGetValue(b.Venue.VendorId.Value, out var vendorName))
                        {
                            p.VendorName = vendorName;
                        }
                    }
                }
            }
            return payments;
        }

        public async Task<Payment> GetPaymentByIdAsync(long id)
        {
            var p = await _paymentRepository.GetByIdAsync(id);
            if (p == null)
            {
                throw new Exception("Payment not found");
            }
            var b = await _bookingRepository.FindByIdWithAssociationsAsync(p.BookingId);
            if (b != null)
            {
                if (b.User != null)
                {
                    p.CustomerName = b.User.FullName;
                }
                if (b.Venue != null)
                {
                    p.VenueName = b.Venue.VenueName;
                    if (b.Venue.VendorId.HasValue)
                    {
                        var vendor = await _userRepository.GetByIdAsync(b.Venue.VendorId.Value);
                        if (vendor != null)
                        {
                            p.VendorName = vendor.FullName;
                        }
                    }
                }
            }
            return p;
        }

        // Review Management
        public async Task<IEnumerable<Review>> GetAllReviewsAsync()
        {
            var reviews = (await _reviewRepository.FindAllWithVenueAsync()).ToList();
            var userIds = reviews
                .Where(r => r.UserId.HasValue)
                .Select(r => r.UserId!.Value)
                .Distinct()
                .ToList();

            var userNameMap = new Dictionary<long, string>();
            if (userIds.Any())
            {
                foreach (var uid in userIds)
                {
                    var user = await _userRepository.GetByIdAsync(uid);
                    if (user != null)
                    {
                        userNameMap[user.Id] = user.FullName;
                    }
                }
            }

            foreach (var r in reviews)
            {
                if (r.UserId.HasValue && userNameMap.TryGetValue(r.UserId.Value, out var userName))
                {
                    r.UserName = userName;
                }
                if (r.Venue != null)
                {
                    r.VenueName = r.Venue.VenueName;
                }
            }
            return reviews;
        }

        public async Task DeleteReviewAsync(long id)
        {
            var review = await _reviewRepository.GetByIdAsync(id);
            if (review != null)
            {
                long venueId = review.VenueId;
                await _reviewRepository.DeleteAsync(review);
                await UpdateVenueRatingAsync(venueId);
            }
        }

        private async Task UpdateVenueRatingAsync(long venueId)
        {
            var venue = await _venueRepository.GetByIdAsync(venueId);
            if (venue == null) return;

            var reviews = (await _reviewRepository.FindByVenueIdAsync(venueId)).ToList();
            double sum = 0.0;
            int count = 0;
            foreach (var r in reviews)
            {
                if (r.IsHidden == false)
                {
                    sum += r.Rating ?? 0;
                    count++;
                }
            }
            if (count > 0)
            {
                venue.AverageRating = Math.Round((sum / count) * 10.0) / 10.0;
                venue.TotalReviews = count;
            }
            else
            {
                venue.AverageRating = 0.0;
                venue.TotalReviews = 0;
            }
            await _venueRepository.UpdateAsync(venue);
        }
    }
}
