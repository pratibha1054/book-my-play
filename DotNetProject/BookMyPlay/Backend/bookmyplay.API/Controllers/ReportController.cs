using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;

namespace bookmyplay.API.Controllers
{
    [ApiController]
    [Route("api/reports")]
    public class ReportController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IReviewRepository _reviewRepository;

        public ReportController(
            IUserRepository userRepository,
            IBookingRepository bookingRepository,
            IPaymentRepository paymentRepository,
            IReviewRepository reviewRepository)
        {
            _userRepository = userRepository;
            _bookingRepository = bookingRepository;
            _paymentRepository = paymentRepository;
            _reviewRepository = reviewRepository;
        }

        [HttpGet("export/{type}/{format}")]
        public async Task<IActionResult> ExportReport(string type, string format)
        {
            var csv = new StringBuilder();

            if ("users".Equals(type, StringComparison.OrdinalIgnoreCase))
            {
                csv.Append("ID,Full Name,Email,Phone,Role\n");
                var list = (await _userRepository.GetAllAsync()).ToList();
                foreach (var u in list)
                {
                    csv.Append(u.Id).Append(",")
                       .Append(Escape(u.FullName)).Append(",")
                       .Append(Escape(u.Email)).Append(",")
                       .Append(Escape(u.Phone)).Append(",")
                       .Append(Escape(u.Role)).Append("\n");
                }
            }
            else if ("vendors".Equals(type, StringComparison.OrdinalIgnoreCase))
            {
                csv.Append("ID,Full Name,Email,Phone,Business Name,Address,City\n");
                var list = (await _userRepository.GetAllAsync())
                    .Where(u => "VENDOR".Equals(u.Role, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                foreach (var u in list)
                {
                    csv.Append(u.Id).Append(",")
                       .Append(Escape(u.FullName)).Append(",")
                       .Append(Escape(u.Email)).Append(",")
                       .Append(Escape(u.Phone)).Append(",")
                       .Append(Escape(u.BusinessName)).Append(",")
                       .Append(Escape(u.Address)).Append(",")
                       .Append(Escape(u.City)).Append("\n");
                }
            }
            else if ("bookings".Equals(type, StringComparison.OrdinalIgnoreCase))
            {
                csv.Append("ID,Venue,Customer,Date,Start,End,Amount,Status\n");
                var list = (await _bookingRepository.FindAllWithAssociationsAsync()).ToList();
                foreach (var b in list)
                {
                    csv.Append(b.Id).Append(",")
                       .Append(Escape(b.Venue != null ? b.Venue.VenueName : "N/A")).Append(",")
                       .Append(Escape(b.User != null ? b.User.FullName : "N/A")).Append(",")
                       .Append(b.BookingDate?.ToString("yyyy-MM-dd") ?? "N/A").Append(",")
                       .Append(b.StartTime?.ToString("hh:mm tt") ?? "N/A").Append(",")
                       .Append(b.EndTime?.ToString("hh:mm tt") ?? "N/A").Append(",")
                       .Append(b.TotalPrice).Append(",")
                       .Append(b.BookingStatus.ToString()).Append("\n");
                }
            }
            else if ("payments".Equals(type, StringComparison.OrdinalIgnoreCase))
            {
                csv.Append("ID,Amount,Status,Transaction ID,Payment Date\n");
                var list = (await _paymentRepository.GetAllAsync()).ToList();
                foreach (var p in list)
                {
                    csv.Append(p.Id).Append(",")
                       .Append(p.Amount).Append(",")
                       .Append(Escape(p.PaymentStatus)).Append(",")
                       .Append(Escape(p.TransactionId)).Append(",")
                       .Append(p.PaymentDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? "N/A").Append("\n");
                }
            }
            else if ("reviews".Equals(type, StringComparison.OrdinalIgnoreCase))
            {
                csv.Append("ID,Venue,User,Rating,Comment,Date\n");
                var list = (await _reviewRepository.FindAllWithVenueAsync()).ToList();
                foreach (var r in list)
                {
                    string userName = "N/A";
                    if (r.UserId.HasValue)
                    {
                        var u = await _userRepository.GetByIdAsync(r.UserId.Value);
                        if (u != null)
                        {
                            userName = u.FullName;
                        }
                    }
                    csv.Append(r.Id).Append(",")
                       .Append(Escape(r.Venue != null ? r.Venue.VenueName : "N/A")).Append(",")
                       .Append(Escape(userName)).Append(",")
                       .Append(r.Rating).Append(",")
                       .Append(Escape(r.Comment)).Append(",")
                       .Append(r.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss")).Append("\n");
                }
            }
            else if ("revenue".Equals(type, StringComparison.OrdinalIgnoreCase))
            {
                csv.Append("Metric,Amount\n");
                var list = (await _bookingRepository.GetAllAsync()).ToList();
                double totalBookingsRev = list
                    .Where(b => b.BookingStatus != BookingStatus.CANCELLED)
                    .Sum(b => b.TotalPrice ?? 0.0);
                csv.Append("Bookings Revenue,").Append(totalBookingsRev).Append("\n");
                csv.Append("Total,").Append(totalBookingsRev).Append("\n");
            }

            var data = Encoding.UTF8.GetBytes(csv.ToString());
            var filename = $"{type.ToLower()}_report.{("excel".Equals(format, StringComparison.OrdinalIgnoreCase) ? "xls" : "csv")}";
            var mediaType = "excel".Equals(format, StringComparison.OrdinalIgnoreCase) ? "application/vnd.ms-excel" : "text/csv";

            return File(data, mediaType, filename);
        }

        private string Escape(string? s)
        {
            if (s == null) return "N/A";
            return "\"" + s.Replace("\"", "\"\"").Replace("\n", " ").Trim() + "\"";
        }
    }
}
