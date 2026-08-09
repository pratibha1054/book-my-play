using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;
using Microsoft.AspNetCore.Http;

namespace bookmyplay.API.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IUserRepository _userRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IVenueRepository _venueRepository;

        public ReviewService(
            IReviewRepository reviewRepository,
            IUserRepository userRepository,
            IBookingRepository bookingRepository,
            IVenueRepository venueRepository)
        {
            _reviewRepository = reviewRepository;
            _userRepository = userRepository;
            _bookingRepository = bookingRepository;
            _venueRepository = venueRepository;
        }

        public async Task<string> AddReviewAsync(Review review)
        {
            if (review.BookingId == null)
            {
                throw new BadHttpRequestException("Booking ID is mandatory.");
            }

            if (review.Rating == null || review.Rating < 1 || review.Rating > 5)
            {
                throw new BadHttpRequestException("Rating is mandatory (1-5 stars).");
            }
            if (string.IsNullOrWhiteSpace(review.Comment))
            {
                throw new BadHttpRequestException("Review comment cannot be empty.");
            }
            if (review.Comment.Length > 500)
            {
                throw new BadHttpRequestException("Review comment must be maximum 500 characters.");
            }

            var booking = await _bookingRepository.GetByIdAsync(review.BookingId.Value);
            if (booking == null)
            {
                throw new BadHttpRequestException("Booking Not Found");
            }

            if (booking.UserId != review.UserId)
            {
                throw new BadHttpRequestException("You do not own this booking.");
            }

            if (booking.BookingStatus != BookingStatus.COMPLETED)
            {
                throw new BadHttpRequestException("You can only review completed bookings.");
            }

            var existingReview = await _reviewRepository.FindByBookingIdAsync(review.BookingId.Value);
            if (existingReview != null)
            {
                throw new BadHttpRequestException("You have already reviewed this booking.");
            }

            review.VenueId = booking.VenueId;
            review.Venue = booking.Venue;
            review.CreatedAt = DateTime.Now;
            review.IsHidden = false;
            await _reviewRepository.AddAsync(review);

            await UpdateVenueRatingAsync(booking.VenueId);
            return "Review Added Successfully";
        }

        public async Task<IEnumerable<Review>> GetReviewsAsync(long venueId)
        {
            var reviews = (await _reviewRepository.FindByVenueIdAsync(venueId)).ToList();
            var filteredReviews = reviews.Where(r => r.IsHidden == false).ToList();
            foreach (var r in filteredReviews)
            {
                await PopulateTransientsAsync(r);
            }
            return filteredReviews;
        }

        public async Task<IEnumerable<Review>> GetReviewsByUserAsync(long userId)
        {
            var reviews = (await _reviewRepository.FindByUserIdAsync(userId)).ToList();
            foreach (var r in reviews)
            {
                await PopulateTransientsAsync(r);
            }
            return reviews;
        }

        public async Task<Review> UpdateReviewAsync(long id, Review request)
        {
            var review = await _reviewRepository.GetByIdAsync(id);
            if (review == null)
            {
                throw new Exception("Review not found");
            }

            if (request.Rating == null || request.Rating < 1 || request.Rating > 5)
            {
                throw new BadHttpRequestException("Rating is mandatory (1-5 stars).");
            }
            if (string.IsNullOrWhiteSpace(request.Comment))
            {
                throw new BadHttpRequestException("Review comment cannot be empty.");
            }
            if (request.Comment.Length > 500)
            {
                throw new BadHttpRequestException("Review comment must be maximum 500 characters.");
            }

            review.Rating = request.Rating;
            review.Title = request.Title;
            review.Comment = request.Comment;
            await _reviewRepository.UpdateAsync(review);

            await UpdateVenueRatingAsync(review.VenueId);
            return review;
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

        public async Task<Review> ReplyToReviewAsync(long reviewId, string reply)
        {
            var review = await _reviewRepository.GetByIdAsync(reviewId);
            if (review == null)
            {
                throw new Exception("Review not found");
            }
            review.VendorReply = reply;
            review.ReplyAt = DateTime.Now;
            await _reviewRepository.UpdateAsync(review);
            return review;
        }

        public async Task<Review> HideReviewAsync(long reviewId, bool isHidden)
        {
            var review = await _reviewRepository.GetByIdAsync(reviewId);
            if (review == null)
            {
                throw new Exception("Review not found");
            }
            review.IsHidden = isHidden;
            await _reviewRepository.UpdateAsync(review);
            await UpdateVenueRatingAsync(review.VenueId);
            return review;
        }

        public async Task<IEnumerable<Review>> GetReviewsByVendorAsync(long vendorId)
        {
            var reviews = (await _reviewRepository.FindByVenueVendorIdAsync(vendorId)).ToList();
            foreach (var r in reviews)
            {
                await PopulateTransientsAsync(r);
            }
            return reviews;
        }

        public async Task<IEnumerable<Review>> GetAllReviewsAsync()
        {
            var reviews = (await _reviewRepository.GetAllAsync()).ToList();
            foreach (var r in reviews)
            {
                await PopulateTransientsAsync(r);
            }
            return reviews;
        }

        private async Task PopulateTransientsAsync(Review r)
        {
            if (r.UserId.HasValue)
            {
                var u = await _userRepository.GetByIdAsync(r.UserId.Value);
                if (u != null)
                {
                    r.UserName = u.FullName;
                    r.UserAvatar = u.ProfilePicture;
                }
            }
            if (r.Venue != null)
            {
                r.VenueName = r.Venue.VenueName;
            }
            else
            {
                var v = await _venueRepository.GetByIdAsync(r.VenueId);
                if (v != null)
                {
                    r.VenueName = v.VenueName;
                }
            }
            if (r.BookingId.HasValue)
            {
                var b = await _bookingRepository.GetByIdAsync(r.BookingId.Value);
                if (b != null)
                {
                    r.BookingDate = b.BookingDate;
                }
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
