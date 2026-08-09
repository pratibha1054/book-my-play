using System.Collections.Generic;
using System.Threading.Tasks;
using bookmyplay.API.Models;

namespace bookmyplay.API.Interfaces
{
    public interface IReviewService
    {
        Task<string> AddReviewAsync(Review review);
        Task<IEnumerable<Review>> GetReviewsAsync(long venueId);
        Task<IEnumerable<Review>> GetReviewsByUserAsync(long userId);
        Task<Review> UpdateReviewAsync(long id, Review request);
        Task DeleteReviewAsync(long id);
        Task<Review> ReplyToReviewAsync(long reviewId, string reply);
        Task<Review> HideReviewAsync(long reviewId, bool isHidden);
        Task<IEnumerable<Review>> GetReviewsByVendorAsync(long vendorId);
        Task<IEnumerable<Review>> GetAllReviewsAsync();
    }
}
