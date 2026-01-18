using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TravelAgencyApp.Models;

namespace TravelAgencyApp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TripPackage> TripPackages => Set<TripPackage>();
        public DbSet<City> Cities => Set<City>();
        public DbSet<Hotel> Hotels => Set<Hotel>();

        public DbSet<WaitingListEntry> WaitingListEntries => Set<WaitingListEntry>();
        public DbSet<BookingRule> BookingRules => Set<BookingRule>();
        public DbSet<EmailLog> EmailLogs => Set<EmailLog>();
        public DbSet<AdminNotification> AdminNotifications => Set<AdminNotification>();

        // ✅ NEW: User notifications
        public DbSet<UserNotification> UserNotifications => Set<UserNotification>();

        // ✅ Bookings (ONLY)
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<TravelAgencyApp.Models.HotelFeedback> HotelFeedbacks { get; set; }
        public DbSet<TripReview> TripReviews { get; set; }
        public DbSet<TravelAgencyApp.Models.CartItem> CartItems { get; set; }




        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Hotel>()
                .HasOne(h => h.City)
                .WithMany(c => c.Hotels)
                .HasForeignKey(h => h.CityId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Booking>()
                .HasOne(b => b.TripPackage)
                .WithMany()
                .HasForeignKey(b => b.TripPackageId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
