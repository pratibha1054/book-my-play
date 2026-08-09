using System;
using bookmyplay.API.Models;

namespace bookmyplay.API.DTOs
{
    public class BookingResponse
    {
        public long? Id { get; set; }

        public long? UserId { get; set; }
        public string? UserName { get; set; }

        public long? VenueId { get; set; }
        public string? VenueName { get; set; }
        public string? City { get; set; }
        public string? ImageUrl { get; set; }
        public string? CategoryName { get; set; }

        public DateOnly? BookingDate { get; set; }
        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }

        public double? TotalPrice { get; set; }
        public double? OriginalAmount { get; set; }
        public double? DiscountAmount { get; set; }
        public string? CouponCode { get; set; }
        public double? FinalAmountPaid { get; set; }

        public string? BookingStatus { get; set; }
        public DateTime? CreatedAt { get; set; }

        public long? SlotId { get; set; }

        public bool IsReviewed { get; set; } = false;

        public long? ReviewId { get; set; }

        // Customer Info
        public string? CustomerName { get; set; }
        public string? CustomerPhone { get; set; }
        public string? CustomerEmail { get; set; }

        // Vendor Info
        public long? VendorId { get; set; }
        public string? VendorName { get; set; }

        // Payment Info
        public string? PaymentStatus { get; set; }
        public string? TransactionId { get; set; }

        public static BookingResponse From(Booking booking)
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
            if (booking.Venue != null)
            {
                vendorId = booking.Venue.VendorId;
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
                OriginalAmount = booking.OriginalAmount,
                DiscountAmount = booking.DiscountAmount,
                CouponCode = booking.CouponCode,
                FinalAmountPaid = booking.FinalAmountPaid,

                BookingStatus = booking.BookingStatus.ToString(),

                CreatedAt = booking.CreatedAt,

                VendorId = vendorId,
                VendorName = "N/A",

                PaymentStatus = "PENDING",
                TransactionId = "N/A"
            };
        }
    }
}
