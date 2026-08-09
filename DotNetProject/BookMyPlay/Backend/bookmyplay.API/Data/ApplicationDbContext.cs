using Microsoft.EntityFrameworkCore;
using bookmyplay.API.Models;

namespace BookMyPlay.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<AboutSettings> AboutSettings { get; set; }
        public DbSet<ContactSettings> ContactSettings { get; set; }
        public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<SportCategoryRequest> SportCategoryRequests { get; set; }
        public DbSet<VendorSubscription> VendorSubscriptions { get; set; }
        public DbSet<Venue> Venues { get; set; }
        public DbSet<VenueImage> VenueImages { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Slot> Slots { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique();
            });

            // SubscriptionPlan configuration
            modelBuilder.Entity<SubscriptionPlan>(entity =>
            {
                entity.Property(sp => sp.Price)
                    .HasColumnType("decimal(18,2)");
            });

            // VendorSubscription configuration
            modelBuilder.Entity<VendorSubscription>(entity =>
            {
                entity.Property(vs => vs.Amount)
                    .HasColumnType("decimal(18,2)");
            });

            // Venue configuration
            modelBuilder.Entity<Venue>(entity =>
            {
                entity.Property(v => v.PricePerHour)
                    .HasColumnType("decimal(18,2)");

                entity.Property(v => v.AverageRating)
                    .HasDefaultValue(0.0);

                entity.Property(v => v.TotalReviews)
                    .HasDefaultValue(0);

                entity.HasOne(v => v.Category)
                    .WithMany()
                    .HasForeignKey(v => v.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // VenueImage configuration
            modelBuilder.Entity<VenueImage>(entity =>
            {
                entity.HasOne(vi => vi.Venue)
                    .WithMany(v => v.Images)
                    .HasForeignKey(vi => vi.VenueId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Booking configuration
            modelBuilder.Entity<Booking>(entity =>
            {
                entity.Property(b => b.TotalPrice)
                    .HasColumnType("decimal(18,2)");

                entity.Property(b => b.OriginalAmount)
                    .HasColumnType("decimal(18,2)");

                entity.Property(b => b.DiscountAmount)
                    .HasColumnType("decimal(18,2)");

                entity.Property(b => b.FinalAmountPaid)
                    .HasColumnType("decimal(18,2)");

                entity.Property(b => b.BookingStatus)
                    .HasConversion<string>();

                entity.HasOne(b => b.User)
                    .WithMany()
                    .HasForeignKey(b => b.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(b => b.Venue)
                    .WithMany()
                    .HasForeignKey(b => b.VenueId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(b => b.Slot)
                    .WithMany()
                    .HasForeignKey(b => b.SlotId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Coupon configuration
            modelBuilder.Entity<Coupon>(entity =>
            {
                entity.HasIndex(c => c.CouponCode).IsUnique();

                entity.Property(c => c.Discount)
                    .HasColumnType("decimal(18,2)");

                entity.Property(c => c.MinOrderAmount)
                    .HasColumnType("decimal(18,2)");
            });

            // Notification configuration
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.Property(n => n.Status)
                    .HasDefaultValue("UNREAD");
            });

            // Payment configuration
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.Property(p => p.Amount)
                    .HasColumnType("decimal(18,2)");
            });

            // Review configuration
            modelBuilder.Entity<Review>(entity =>
            {
                entity.HasOne(r => r.Venue)
                    .WithMany(v => v.Reviews)
                    .HasForeignKey(r => r.VenueId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}