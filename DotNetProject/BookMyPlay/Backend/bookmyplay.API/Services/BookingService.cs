using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using bookmyplay.API.DTOs;
using bookmyplay.API.Exceptions;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;

namespace bookmyplay.API.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IUserRepository _userRepository;
        private readonly IVenueRepository _venueRepository;
        private readonly ISlotRepository _slotRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly ICouponRepository _couponRepository;

        public BookingService(
            IBookingRepository bookingRepository,
            IUserRepository userRepository,
            IVenueRepository venueRepository,
            ISlotRepository slotRepository,
            IPaymentRepository paymentRepository,
            ICouponRepository couponRepository)
        {
            _bookingRepository = bookingRepository;
            _userRepository = userRepository;
            _venueRepository = venueRepository;
            _slotRepository = slotRepository;
            _paymentRepository = paymentRepository;
            _couponRepository = couponRepository;
        }

        public async Task<BookingResponse> CreateBookingAsync(CreateBookingRequest request)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId ?? 0);
            if (user == null)
            {
                throw new Exception("User Not Found");
            }

            var venue = await _venueRepository.GetByIdAsync(request.VenueId ?? 0);
            if (venue == null)
            {
                throw new Exception("Venue Not Found");
            }

            Slot? slot = null;
            if (request.SlotId.HasValue)
            {
                slot = await _slotRepository.FindByIdForUpdateAsync(request.SlotId.Value);
            }

            if (slot == null && request.BookingDate.HasValue && request.StartTime.HasValue && request.EndTime.HasValue)
            {
                var existingSlots = await _slotRepository.FindByVenueIdAsync(request.VenueId ?? 0);
                slot = existingSlots.FirstOrDefault(s =>
                    s.SlotDate == request.BookingDate.Value &&
                    s.StartTime == request.StartTime.Value &&
                    s.EndTime == request.EndTime.Value);
            }

            if (slot != null && slot.IsBooked)
            {
                throw new SlotAlreadyBookedException("This slot has already been booked by another user.");
            }

            if (slot == null && request.BookingDate.HasValue && request.StartTime.HasValue && request.EndTime.HasValue)
            {
                slot = new Slot
                {
                    VenueId = request.VenueId,
                    SlotDate = request.BookingDate,
                    StartTime = request.StartTime,
                    EndTime = request.EndTime,
                    IsBooked = false
                };
                await _slotRepository.AddAsync(slot);
            }

            if (slot == null)
            {
                throw new Exception("Slot details are invalid.");
            }

            double durationInMinutes = 0;
            if (slot.StartTime.HasValue && slot.EndTime.HasValue)
            {
                durationInMinutes = (slot.EndTime.Value - slot.StartTime.Value).TotalMinutes;
            }

            double originalPrice = ((venue.PricePerHour ?? 0.0) * durationInMinutes) / 60.0;
            double discountAmount = 0.0;
            double finalPrice = originalPrice;
            string? appliedCouponCode = null;

            if (!string.IsNullOrWhiteSpace(request.CouponCode))
            {
                var code = request.CouponCode.Trim();
                var coupon = await _couponRepository.FindByCouponCodeAsync(code);
                if (coupon == null)
                {
                    throw new Exception("Invalid Coupon Code");
                }

                if (!"ACTIVE".Equals(coupon.Status, StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception("Coupon is inactive.");
                }

                var today = DateOnly.FromDateTime(DateTime.Today);
                if (coupon.ExpiryDate.HasValue && coupon.ExpiryDate.Value < today)
                {
                    throw new Exception("Coupon is expired.");
                }

                if (coupon.UsageLimit.HasValue && coupon.UsageCount >= coupon.UsageLimit.Value)
                {
                    throw new Exception("Coupon usage limit exceeded.");
                }

                appliedCouponCode = coupon.CouponCode;
                discountAmount = (originalPrice * (coupon.Discount ?? 0.0)) / 100.0;
                finalPrice = originalPrice - discountAmount;

                // Increment usage count
                coupon.UsageCount++;
                await _couponRepository.UpdateAsync(coupon);
            }

            var booking = new Booking
            {
                UserId = user.Id,
                User = user,
                VenueId = venue.Id,
                Venue = venue,
                SlotId = slot.Id,
                Slot = slot,
                BookingDate = slot.SlotDate,
                StartTime = slot.StartTime,
                EndTime = slot.EndTime,
                TotalPrice = finalPrice,
                OriginalAmount = originalPrice,
                DiscountAmount = discountAmount,
                CouponCode = appliedCouponCode,
                FinalAmountPaid = finalPrice,
                BookingStatus = BookingStatus.CONFIRMED,
                CreatedAt = DateTime.Now
            };

            await _bookingRepository.AddAsync(booking);

            // Automatically create payment record
            var payment = new Payment
            {
                BookingId = booking.Id,
                Amount = booking.TotalPrice ?? 0.0,
                PaymentMethod = "ONLINE",
                PaymentStatus = "SUCCESS",
                PaymentId = "PAY-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                TransactionId = "TXN-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                PaymentDate = DateTime.Now,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            await _paymentRepository.AddAsync(payment);

            // Mark the slot as booked
            slot.IsBooked = true;
            await _slotRepository.UpdateAsync(slot);

            return await MapToBookingResponseAsync(booking);
        }

        public async Task<IEnumerable<BookingResponse>> GetBookingsByUserAsync(long userId)
        {
            var bookings = (await _bookingRepository.FindByUserIdAsync(userId)).ToList();
            var today = DateOnly.FromDateTime(DateTime.Today);

            bool hasUpdates = false;
            foreach (var booking in bookings)
            {
                if (booking.BookingStatus == BookingStatus.CONFIRMED && booking.BookingDate.HasValue && booking.BookingDate.Value < today)
                {
                    booking.BookingStatus = BookingStatus.COMPLETED;
                    hasUpdates = true;
                }
            }
            if (hasUpdates)
            {
                foreach (var b in bookings.Where(x => x.BookingStatus == BookingStatus.COMPLETED))
                {
                    await _bookingRepository.UpdateAsync(b);
                }
            }

            var vendorIds = bookings
                .Where(b => b.Venue != null && b.Venue.VendorId.HasValue)
                .Select(b => b.Venue.VendorId!.Value)
                .Distinct()
                .ToList();

            var vendorMap = new Dictionary<long, string>();
            if (vendorIds.Any())
            {
                foreach (var vid in vendorIds)
                {
                    var vendor = await _userRepository.GetByIdAsync(vid);
                    if (vendor != null)
                    {
                        vendorMap[vendor.Id] = vendor.FullName;
                    }
                }
            }

            var bookingIds = bookings.Select(b => b.Id).ToList();
            var paymentsMap = new Dictionary<long, List<Payment>>();
            if (bookingIds.Any())
            {
                var payments = await _paymentRepository.FindByBookingIdInAsync(bookingIds);
                foreach (var p in payments)
                {
                    if (!paymentsMap.TryGetValue(p.BookingId, out var pList))
                    {
                        pList = new List<Payment>();
                        paymentsMap[p.BookingId] = pList;
                    }
                    pList.Add(p);
                }
            }

            return bookings.Select(b => MapToBookingResponse(b, vendorMap, paymentsMap)).ToList();
        }

        public async Task<IEnumerable<BookingResponse>> GetBookingsByVendorAsync(long vendorId)
        {
            var bookings = (await _bookingRepository.FindByVenueVendorIdAsync(vendorId)).ToList();
            var today = DateOnly.FromDateTime(DateTime.Today);

            bool hasUpdates = false;
            foreach (var booking in bookings)
            {
                if (booking.BookingStatus == BookingStatus.CONFIRMED && booking.BookingDate.HasValue && booking.BookingDate.Value < today)
                {
                    booking.BookingStatus = BookingStatus.COMPLETED;
                    hasUpdates = true;
                }
            }
            if (hasUpdates)
            {
                foreach (var b in bookings.Where(x => x.BookingStatus == BookingStatus.COMPLETED))
                {
                    await _bookingRepository.UpdateAsync(b);
                }
            }

            var vendorMap = new Dictionary<long, string>();
            var vendor = await _userRepository.GetByIdAsync(vendorId);
            if (vendor != null)
            {
                vendorMap[vendor.Id] = vendor.FullName;
            }

            var bookingIds = bookings.Select(b => b.Id).ToList();
            var paymentsMap = new Dictionary<long, List<Payment>>();
            if (bookingIds.Any())
            {
                var payments = await _paymentRepository.FindByBookingIdInAsync(bookingIds);
                foreach (var p in payments)
                {
                    if (!paymentsMap.TryGetValue(p.BookingId, out var pList))
                    {
                        pList = new List<Payment>();
                        paymentsMap[p.BookingId] = pList;
                    }
                    pList.Add(p);
                }
            }

            return bookings.Select(b => MapToBookingResponse(b, vendorMap, paymentsMap)).ToList();
        }

        public async Task<string> CancelBookingAsync(long bookingId)
        {
            var booking = await _bookingRepository.FindByIdWithAssociationsAsync(bookingId);
            if (booking == null)
            {
                throw new Exception("Booking Not Found");
            }

            if (booking.BookingStatus == BookingStatus.CANCELLED)
            {
                return "Booking Already Cancelled";
            }

            if (booking.Slot != null)
            {
                booking.Slot.IsBooked = false;
                await _slotRepository.UpdateAsync(booking.Slot);
            }

            booking.BookingStatus = BookingStatus.CANCELLED;
            await _bookingRepository.UpdateAsync(booking);

            var payments = (await _paymentRepository.FindByBookingIdAsync(bookingId)).ToList();
            foreach (var p in payments)
            {
                p.PaymentStatus = "REFUNDED";
                await _paymentRepository.UpdateAsync(p);
            }

            return "Booking Cancelled Successfully";
        }

        public async Task<BookingResponse> GetBookingByIdAsync(long bookingId)
        {
            var booking = await _bookingRepository.FindByIdWithAssociationsAsync(bookingId);
            if (booking == null)
            {
                throw new Exception("Booking Not Found");
            }

            return await MapToBookingResponseAsync(booking);
        }

        public async Task<string> RescheduleBookingAsync(long bookingId, long newSlotId)
        {
            var booking = await _bookingRepository.FindByIdWithAssociationsAsync(bookingId);
            if (booking == null)
            {
                throw new Exception("Booking Not Found");
            }

            if (booking.BookingStatus == BookingStatus.CANCELLED)
            {
                return "Cannot reschedule a cancelled booking";
            }

            var newSlot = await _slotRepository.GetByIdAsync(newSlotId);
            if (newSlot == null)
            {
                throw new Exception("New Slot Not Found");
            }

            if (newSlot.IsBooked)
            {
                return "New slot is already booked";
            }

            if (booking.Slot != null)
            {
                booking.Slot.IsBooked = false;
                await _slotRepository.UpdateAsync(booking.Slot);
            }

            newSlot.IsBooked = true;
            await _slotRepository.UpdateAsync(newSlot);

            booking.SlotId = newSlot.Id;
            booking.Slot = newSlot;
            booking.BookingDate = newSlot.SlotDate;
            booking.StartTime = newSlot.StartTime;
            booking.EndTime = newSlot.EndTime;
            await _bookingRepository.UpdateAsync(booking);

            return "Booking Rescheduled Successfully";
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
                OriginalAmount = booking.OriginalAmount,
                DiscountAmount = booking.DiscountAmount,
                CouponCode = booking.CouponCode,
                FinalAmountPaid = booking.FinalAmountPaid,
                BookingStatus = booking.BookingStatus.ToString(),
                CreatedAt = booking.CreatedAt,
                VendorId = vendorId,
                VendorName = vendorName,
                PaymentStatus = paymentStatus,
                TransactionId = transactionId
            };
        }
    }
}
