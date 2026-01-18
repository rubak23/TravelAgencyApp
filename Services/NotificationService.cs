using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TravelAgencyApp.Data;
using TravelAgencyApp.Models;

namespace TravelAgencyApp.Services
{
    public static class NotificationService
    {
        // ✅ Normalize email (trim + lower) to avoid duplicates/mismatch
        public static string NormalizeEmail(string? email)
            => (email ?? "").Trim().ToLowerInvariant();

        // ✅ Add notification for a specific user email
        public static async Task AddUserNotificationAsync(
            ApplicationDbContext db,
            string? userEmail,
            string title,
            string message,
            int? tripPackageId = null)
        {
            var email = NormalizeEmail(userEmail);
            if (string.IsNullOrWhiteSpace(email))
                return; // no email => do nothing

            var n = new UserNotification
            {
                UserEmail = email,
                Title = title ?? "",
                Message = message ?? "",
                IsRead = false,
                CreatedAt = DateTime.Now,
                TripPackageId = tripPackageId
            };

            db.UserNotifications.Add(n);
            await db.SaveChangesAsync();
        }

        // ✅ Mark all notifications as read for a user
        public static async Task MarkAllReadAsync(ApplicationDbContext db, string? userEmail)
        {
            var email = NormalizeEmail(userEmail);
            if (string.IsNullOrWhiteSpace(email))
                return;

            var list = await db.UserNotifications
                .Where(x => (x.UserEmail ?? "").Trim().ToLower() == email && !x.IsRead)
                .ToListAsync();

            foreach (var x in list)
                x.IsRead = true;

            await db.SaveChangesAsync();
        }

        // ✅ Mark one notification as read (only for that user)
        public static async Task MarkReadAsync(ApplicationDbContext db, int id, string? userEmail)
        {
            var email = NormalizeEmail(userEmail);
            if (string.IsNullOrWhiteSpace(email))
                return;

            var n = await db.UserNotifications.FirstOrDefaultAsync(x =>
                x.Id == id &&
                (x.UserEmail ?? "").Trim().ToLower() == email);

            if (n == null) return;

            n.IsRead = true;
            await db.SaveChangesAsync();
        }
    }
}
