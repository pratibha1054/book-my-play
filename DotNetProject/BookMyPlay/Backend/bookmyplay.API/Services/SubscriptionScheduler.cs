using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using bookmyplay.API.Interfaces;
using bookmyplay.API.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace bookmyplay.API.Services
{
    public class SubscriptionScheduler : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<SubscriptionScheduler> _logger;

        public SubscriptionScheduler(IServiceScopeFactory scopeFactory, ILogger<SubscriptionScheduler> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Wait for 1 minute before running the first check to allow server startup to complete
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Subscription expiration check task running.");
                try
                {
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var subscriptionRepository = scope.ServiceProvider.GetRequiredService<IVendorSubscriptionRepository>();
                        var notificationRepository = scope.ServiceProvider.GetRequiredService<INotificationRepository>();

                        await CheckSubscriptionExpirationsAsync(subscriptionRepository, notificationRepository);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred during subscription expiration check.");
                }

                // Check once every 24 hours
                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
        }

        private async Task CheckSubscriptionExpirationsAsync(
            IVendorSubscriptionRepository subscriptionRepository,
            INotificationRepository notificationRepository)
        {
            var activeSubscriptions = (await subscriptionRepository.GetAllAsync())
                .Where(s => "ACTIVE".Equals(s.Status, StringComparison.OrdinalIgnoreCase))
                .Where(s => s.ExpiryDate.HasValue && s.VendorId.HasValue)
                .ToList();

            var today = DateOnly.FromDateTime(DateTime.Today);

            foreach (var sub in activeSubscriptions)
            {
                int daysRemaining = sub.ExpiryDate!.Value.DayNumber - today.DayNumber;

                if (daysRemaining <= 0)
                {
                    sub.Status = "EXPIRED";
                    sub.PaymentStatus = "EXPIRED";
                    await subscriptionRepository.UpdateAsync(sub);

                    await CreateSystemNotificationAsync(
                        notificationRepository,
                        sub.VendorId!.Value,
                        "Subscription Expired",
                        "Your free trial / subscription plan has expired. Please purchase a new plan to resume publishing and managing your venues."
                    );
                }
                else if (daysRemaining == 7)
                {
                    await CreateSystemNotificationAsync(
                        notificationRepository,
                        sub.VendorId!.Value,
                        "Subscription Expiry Reminder (7 Days)",
                        $"Your current plan ({sub.PlanName}) has only 7 days remaining. Purchase a paid subscription plan soon to continue without interruption!"
                    );
                }
                else if (daysRemaining == 3)
                {
                    await CreateSystemNotificationAsync(
                        notificationRepository,
                        sub.VendorId!.Value,
                        "Subscription Expiry Reminder (3 Days)",
                        $"Your current plan ({sub.PlanName}) has only 3 days remaining. Please purchase a subscription plan."
                    );
                }
            }
        }

        private async Task CreateSystemNotificationAsync(
            INotificationRepository notificationRepository,
            long userId,
            string title,
            string message)
        {
            var list = await notificationRepository.FindByUserIdOrderByCreatedAtDescAsync(userId);
            var exists = list.Any(n => title.Equals(n.Title, StringComparison.OrdinalIgnoreCase)
                                        && n.CreatedAt.Date == DateTime.Today);

            if (!exists)
            {
                var notif = new Notification
                {
                    UserId = userId,
                    Title = title,
                    Message = message,
                    Type = "SYSTEM",
                    Status = "UNREAD",
                    CreatedAt = DateTime.Now
                };
                await notificationRepository.AddAsync(notif);
            }
        }
    }
}
