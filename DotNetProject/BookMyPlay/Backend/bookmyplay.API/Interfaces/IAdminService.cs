using System.Collections.Generic;
using System.Threading.Tasks;
using bookmyplay.API.DTOs;
using bookmyplay.API.Models;

namespace bookmyplay.API.Interfaces
{
    public interface IAdminService
    {
        Task<AdminDashboardResponse> GetDashboardAsync();

        // User Management
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User> GetUserByIdAsync(long id);
        Task<User> UpdateUserAsync(long id, User user);
        Task DeleteUserAsync(long id);

        // Vendor Management
        Task<IEnumerable<User>> GetAllVendorsAsync();
        Task<User> GetVendorByIdAsync(long id);
        Task<User> UpdateVendorAsync(long id, User vendor);
        Task DeleteVendorAsync(long id);

        // Venue Management
        Task<IEnumerable<Venue>> GetAllVenuesAsync();
        Task<Venue> GetVenueByIdAsync(long id);
        Task<Venue> UpdateVenueAsync(long id, Venue venue);
        Task DeleteVenueAsync(long id);

        // Category Management
        Task<Category> CreateCategoryAsync(Category category);
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
        Task<Category> UpdateCategoryAsync(long id, Category category);
        Task DeleteCategoryAsync(long id);

        // Booking Management
        Task<IEnumerable<BookingResponse>> GetAllBookingsAsync();
        Task<BookingResponse> GetBookingByIdAsync(long id);
        Task DeleteBookingAsync(long id);

        // Payment Management
        Task<IEnumerable<Payment>> GetAllPaymentsAsync();
        Task<Payment> GetPaymentByIdAsync(long id);

        // Review Management
        Task<IEnumerable<Review>> GetAllReviewsAsync();
        Task DeleteReviewAsync(long id);

        // Authentication
        Task<LoginResponse> LoginAdminAsync(LoginRequest request);
    }
}
