using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;

namespace bookmyplay.API.Services
{
    public class AIService : IAIService
    {
        private readonly IVenueRepository _venueRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ICouponRepository _couponRepository;
        private readonly IReviewRepository _reviewRepository;
        private readonly HttpClient _httpClient;

        public AIService(
            IVenueRepository venueRepository,
            ICategoryRepository categoryRepository,
            ICouponRepository couponRepository,
            IReviewRepository reviewRepository,
            HttpClient httpClient)
        {
            _venueRepository = venueRepository;
            _categoryRepository = categoryRepository;
            _couponRepository = couponRepository;
            _reviewRepository = reviewRepository;
            _httpClient = httpClient;
        }

        public async Task<string> GetAIChatResponseAsync(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return "Please ask a question, and I will be happy to help!";
            }

            var lowerMessage = message.ToLower();

            // 1. Try Gemini API if key is available in environment
            var geminiApiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            if (!string.IsNullOrWhiteSpace(geminiApiKey))
            {
                try
                {
                    return await CallGeminiApiAsync(message, geminiApiKey);
                }
                catch (Exception)
                {
                    // Fall back to local search engine
                }
            }

            // 2. Local Fallback Search Engine (Grounding on real DB data)
            return await GetLocalFallbackResponseAsync(lowerMessage);
        }

        private async Task<string> CallGeminiApiAsync(string userMessage, string apiKey)
        {
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

            // Fetch DB Context
            var venues = await _venueRepository.GetAllAsync();
            var categories = await _categoryRepository.GetAllAsync();
            var coupons = (await _couponRepository.GetAllAsync())
                .Where(c => "ACTIVE".Equals(c.Status, StringComparison.OrdinalIgnoreCase))
                .ToList();

            // Build context description
            var context = new System.Text.StringBuilder();
            context.Append("You are BookMyPlay AI, a smart sports booking assistant. Here is the actual database content you can use:\n\n");

            context.Append("Sports Categories available:\n");
            foreach (var cat in categories)
            {
                context.Append($"- {cat.CategoryName} (ID: {cat.Id})\n");
            }

            context.Append("\nActive Coupons & Offers:\n");
            foreach (var c in coupons)
            {
                context.Append($"- {c.CouponCode}: {c.Discount}% off. Status: {c.Status}\n");
            }

            context.Append("\nVenues listed on BookMyPlay:\n");
            foreach (var v in venues)
            {
                context.Append($"- ID: {v.Id}")
                    .Append($", Name: {v.VenueName}")
                    .Append($", Sport: {v.Category?.CategoryName}")
                    .Append($", City: {v.City}")
                    .Append($", Price: {v.PricePerHour}/hr")
                    .Append($", Address: {v.Address}")
                    .Append($", Timings: {v.OpenTime} - {v.CloseTime}\n");
            }

            context.Append("\nInstruction:\n");
            context.Append("1. Keep recommendations grounded strictly in the data provided above. Do not hallucinate fake venues.\n");
            context.Append("2. When suggesting a venue, format its name in bold and output the exact relative URL: [View Details](/venue/ID) where ID is the venue ID.\n");
            context.Append("3. Keep answers concise, helpful, and professional in markdown format.\n");

            var prompt = context.ToString() + "\nUser question: " + userMessage;

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                }
            };

            using var response = await _httpClient.PostAsJsonAsync(url, requestBody);
            if (response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadFromJsonAsync<System.Text.Json.Nodes.JsonNode>();
                var text = body?["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString();
                if (text != null)
                {
                    return text;
                }
            }

            throw new Exception("Unexpected response from Gemini API");
        }

        private async Task<string> GetLocalFallbackResponseAsync(string message)
        {
            // A. Static FAQ responses
            if (message.Contains("cancel") || message.Contains("policy") || message.Contains("refund"))
            {
                return "**Cancellation & Refund Policy:**\n\n" +
                       "- Bookings can be cancelled up to **24 hours prior** to the scheduled slot start time for a full refund.\n" +
                       "- Cancellations made within 24 hours of the slot start time are non-refundable.\n" +
                       "- Refunds are automatically processed back to your original payment method within **5-7 business days**.";
            }
            if (message.Contains("how do i book") || message.Contains("how to book") || message.Contains("booking help") || message.Contains("step to book"))
            {
                return "**How to Book a Sports Venue:**\n\n" +
                       "1. Browse through the available sports categories or use the search bar on the Home page.\n" +
                       "2. Select the venue you like to see details, reviews, and maps.\n" +
                       "3. Choose your desired date and click one or more available time slots.\n" +
                       "4. Proceed to booking, apply coupons if any, and pay securely online.\n" +
                       "5. Your booking confirmation and details will be available on your **User Dashboard > My Bookings**.";
            }
            if (message.Contains("payment") || message.Contains("pay"))
            {
                return "**Payment Methods:**\n\n" +
                       "- We accept all secure payment methods: Credit/Debit Cards, UPI, Net Banking, and major mobile wallets.\n" +
                       "- All payments are processed through safe, encrypted, and certified payment gateways.";
            }
            if (message.Contains("register as vendor") || message.Contains("vendor registration") || message.Contains("partner") || message.Contains("list my venue") || message.Contains("add my turf"))
            {
                return "**Vendor Registration & Listing:**\n\n" +
                       "- You can partner with BookMyPlay by registering a vendor account on our **[Register Page](/register)**.\n" +
                       "- Once registered, choose **Vendor** role, log in, and you will have full access to add venues, create custom slots, configure pricing, and track slot booking analytics.";
            }
            if (message.Contains("support") || message.Contains("contact") || message.Contains("help") || message.Contains("customer care"))
            {
                return "**BookMyPlay Customer Support:**\n\n" +
                       "- 📧 **Email Support:** support@bookmyplay.com\n" +
                       "- 📞 **Phone Support:** +1-800-PLAY-NOW (Toll Free)\n" +
                       "- ⏰ **Operational Hours:** Monday to Sunday (9:00 AM - 9:00 PM)";
            }
            if (message.Contains("account") || message.Contains("profile") || message.Contains("dashboard"))
            {
                return "**Account & Profile Management:**\n\n" +
                       "- You can manage your details in your **Dashboard** once logged in.\n" +
                       "- Track your active bookings, view notifications, save favorite venues, write reviews, and update your profile details under the user settings tab.";
            }

            // B. Coupon list search
            if (message.Contains("coupon") || message.Contains("offer") || message.Contains("discount") || message.Contains("promo"))
            {
                var coupons = (await _couponRepository.GetAllAsync())
                    .Where(c => "ACTIVE".Equals(c.Status, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                if (!coupons.Any())
                {
                    return "We don't have any active discount coupons at the moment. Please check back later!";
                }
                var sb = new System.Text.StringBuilder("**Active Coupons & Offers:**\n\n");
                foreach (var c in coupons)
                {
                    sb.Append($"- 🏷️ **{c.CouponCode}**: Get **{c.Discount}% off** on your next booking! (Status: Active)\n");
                }
                return sb.ToString();
            }

            // C. Sport categories list search
            if (message.Contains("which sports") || message.Contains("what sports") || message.Contains("available sports") || message.Contains("list of sports"))
            {
                var categories = await _categoryRepository.GetAllAsync();
                if (!categories.Any())
                {
                    return "We offer booking slots for various popular sports like Cricket, Football, Badminton, and Tennis. No specific categories found in database.";
                }
                var sb = new System.Text.StringBuilder("**Available Sports on BookMyPlay:**\n\n");
                foreach (var cat in categories)
                {
                    sb.Append($"- {cat.CategoryName} - {(cat.Description != null ? cat.Description : "Book venues and play!")}\n");
                }
                return sb.ToString();
            }

            // D. Dynamic database matching (City, Sport, Price Filters)
            var venues = (await _venueRepository.GetAllAsync()).ToList();
            if (!venues.Any())
            {
                return "No sports venues are currently listed in the database. Please list a venue as a vendor to start booking!";
            }

            // 1. Identify category/sport
            Category? matchedCategory = null;
            var categoriesList = (await _categoryRepository.GetAllAsync()).ToList();
            foreach (var cat in categoriesList)
            {
                if (cat.CategoryName != null && message.Contains(cat.CategoryName.ToLower()))
                {
                    matchedCategory = cat;
                    break;
                }
            }

            // 2. Identify city
            string? matchedCity = null;
            var cities = venues.Where(v => v.City != null).Select(v => v.City.ToLower()).Distinct().ToList();
            foreach (var city in cities)
            {
                if (message.Contains(city))
                {
                    matchedCity = city;
                    break;
                }
            }

            // 3. Identify price limit ("under 700", "below 500")
            double? maxPrice = null;
            var priceRegex = new Regex(@"(under|below|less than|max|maximum|budget|price of)\s*[₹rs]*\s*(\d+)", RegexOptions.IgnoreCase);
            var match = priceRegex.Match(message);
            if (match.Success)
            {
                if (double.TryParse(match.Groups[2].Value, out double parsedPrice))
                {
                    maxPrice = parsedPrice;
                }
            }

            // Apply filters
            var filteredVenues = new List<Venue>(venues);

            if (matchedCategory != null)
            {
                filteredVenues = filteredVenues.Where(v => v.CategoryId == matchedCategory.Id).ToList();
            }

            if (matchedCity != null)
            {
                filteredVenues = filteredVenues.Where(v => v.City != null && v.City.ToLower().Contains(matchedCity)).ToList();
            }

            if (maxPrice.HasValue)
            {
                filteredVenues = filteredVenues.Where(v => v.PricePerHour.HasValue && v.PricePerHour.Value <= maxPrice.Value).ToList();
            }

            // Handle sorting: "cheapest" or "budget"
            if (message.Contains("cheap") || message.Contains("budget") || message.Contains("lowest price") || (message.Contains("price") && !message.Contains("price desc")))
            {
                filteredVenues = filteredVenues.OrderBy(v => v.PricePerHour ?? double.MaxValue).ToList();
            }

            // Handle sorting: "top rated" or "best" or "highest"
            bool requireRatingSort = message.Contains("top-rated") || message.Contains("top rated") || message.Contains("best") || message.Contains("popular") || message.Contains("rating");
            if (requireRatingSort)
            {
                var reviews = (await _reviewRepository.GetAllAsync()).ToList();
                var reviewsByVenue = reviews.GroupBy(r => r.VenueId).ToDictionary(g => g.Key, g => g.ToList());

                filteredVenues = filteredVenues.OrderByDescending(v =>
                    reviewsByVenue.TryGetValue(v.Id, out var rList)
                        ? rList.Average(r => r.Rating ?? 0)
                        : 0.0).ToList();
            }

            // Format result list
            if (filteredVenues.Any())
            {
                var sb = new System.Text.StringBuilder();
                sb.Append("Here are some matching venues we found on BookMyPlay:\n\n");

                int limit = Math.Min(filteredVenues.Count, 5);
                for (int i = 0; i < limit; i++)
                {
                    var v = filteredVenues[i];
                    sb.Append($"{i + 1}. 🏟️ **{v.VenueName}**\n")
                        .Append($"   - **Sport:** {v.Category?.CategoryName}\n")
                        .Append($"   - **Location:** {v.City} ({v.Address})\n")
                        .Append($"   - **Price:** ₹{v.PricePerHour}/hour\n")
                        .Append($"   - **Link:** [View Details & Book](/venue/{v.Id})\n\n");
                }
                return sb.ToString();
            }

            return "I'm sorry, I couldn't find any specific venues matching your query. Would you like to check our available sports categories, coupons, or view help with bookings?";
        }
    }
}
