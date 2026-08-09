using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;

namespace bookmyplay.API.Controllers
{
    [ApiController]
    [Route("api/reviews")]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpPost]
        public async Task<ActionResult<string>> AddReview([FromBody] Review review)
        {
            try
            {
                var result = await _reviewService.AddReviewAsync(review);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet("{venueId}")]
        public async Task<ActionResult<IEnumerable<Review>>> GetReviews(long venueId)
        {
            var reviews = await _reviewService.GetReviewsAsync(venueId);
            return Ok(reviews);
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<Review>>> GetReviewsByUser(long userId)
        {
            var reviews = await _reviewService.GetReviewsByUserAsync(userId);
            return Ok(reviews);
        }

        [HttpPut("{reviewId}")]
        public async Task<ActionResult<Review>> UpdateReview(long reviewId, [FromBody] Review review)
        {
            try
            {
                var updated = await _reviewService.UpdateReviewAsync(reviewId, review);
                return Ok(updated);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete("{reviewId}")]
        public async Task<ActionResult<string>> DeleteReview(long reviewId)
        {
            try
            {
                await _reviewService.DeleteReviewAsync(reviewId);
                return Ok("Review Deleted Successfully");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Review>>> GetAllReviews()
        {
            var reviews = await _reviewService.GetAllReviewsAsync();
            return Ok(reviews);
        }

        [HttpGet("vendor/{vendorId}")]
        public async Task<ActionResult<IEnumerable<Review>>> GetReviewsByVendor(long vendorId)
        {
            var reviews = await _reviewService.GetReviewsByVendorAsync(vendorId);
            return Ok(reviews);
        }

        [HttpPut("{reviewId}/reply")]
        public async Task<IActionResult> ReplyToReview(long reviewId)
        {
            try
            {
                using var reader = new StreamReader(Request.Body);
                var reply = await reader.ReadToEndAsync();
                var updated = await _reviewService.ReplyToReviewAsync(reviewId, reply);
                return Ok(updated);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("{reviewId}/hide")]
        public async Task<ActionResult<Review>> HideReview(long reviewId)
        {
            try
            {
                var updated = await _reviewService.HideReviewAsync(reviewId, true);
                return Ok(updated);
            }
            catch (Exception e) {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("{reviewId}/restore")]
        public async Task<ActionResult<Review>> RestoreReview(long reviewId)
        {
            try
            {
                var updated = await _reviewService.HideReviewAsync(reviewId, false);
                return Ok(updated);
            }
            catch (Exception e) {
                return BadRequest(e.Message);
            }
        }
    }
}
