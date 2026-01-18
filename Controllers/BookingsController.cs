using System;
using System.Linq;
using System.Threading.Tasks;
using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelAgencyApp.Data;
using TravelAgencyApp.Models;

namespace TravelAgencyApp.Controllers
{
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public BookingsController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // User dashboard: My bookings
        public async Task<IActionResult> My()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var list = await _db.Bookings
                .Include(b => b.TripPackage)
                .Where(b => b.UserId == user.Id)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return View(list);
        }

        // Show checkout page (NO storing card)
        // Show checkout page (NO storing card)
        [HttpGet]
        public async Task<IActionResult> Checkout(int tripId)
        {
            var trip = await _db.TripPackages
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == tripId && t.IsVisible);

            if (trip == null) return NotFound();

            // ✅ Block booking for past trips (must be BEFORE return View)
            if (trip.StartDate.Date < DateTime.Today)
            {
                TempData["err"] = "This trip date has already passed. Booking is disabled.";
                return RedirectToAction("Details", "Explore", new { id = tripId });
            }

            if (trip.AvailableRooms <= 0)
            {
                TempData["err"] = "This trip is fully booked. You can join the waiting list.";
                return RedirectToAction("Details", "Explore", new { id = tripId });
            }

            return View(trip);
        }


        // Confirm payment -> creates booking + decrements rooms (ATOMIC)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmPayment(int tripId, string cardNumber, string expiry)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var cleaned = (cardNumber ?? "").Replace(" ", "");
            if (cleaned.Length < 12)
            {
                TempData["err"] = "Invalid card number.";
                return RedirectToAction(nameof(Checkout), new { tripId });
            }

            // ✅ Validate expiry (MM/YY) and must not be expired
            if (string.IsNullOrWhiteSpace(expiry))
            {
                TempData["err"] = "Invalid expiry date.";
                return RedirectToAction(nameof(Checkout), new { tripId });
            }

            expiry = expiry.Trim();

            // expected "MM/YY"
            if (expiry.Length != 5 || expiry[2] != '/')
            {
                TempData["err"] = "Invalid expiry format. Use MM/YY.";
                return RedirectToAction(nameof(Checkout), new { tripId });
            }

            var mmPart = expiry.Substring(0, 2);
            var yyPart = expiry.Substring(3, 2);

            if (!int.TryParse(mmPart, out int mm) || !int.TryParse(yyPart, out int yy) || mm < 1 || mm > 12)
            {
                TempData["err"] = "Invalid expiry date.";
                return RedirectToAction(nameof(Checkout), new { tripId });
            }

            // convert YY -> YYYY (e.g., 25 -> 2025)
            int year = 2000 + yy;

            // Card valid through the end of the expiry month
            DateTime lastMomentOfExpiryMonth;
            try
            {
                lastMomentOfExpiryMonth = new DateTime(year, mm, 1).AddMonths(1).AddTicks(-1);
            }
            catch
            {
                TempData["err"] = "Invalid expiry date.";
                return RedirectToAction(nameof(Checkout), new { tripId });
            }

            if (lastMomentOfExpiryMonth < DateTime.Now)
            {
                TempData["err"] = "Card is expired. Please use a valid card.";
                return RedirectToAction(nameof(Checkout), new { tripId });
            }

            var today = DateTime.Today;

            // Limit: max 3 upcoming confirmed bookings
            var upcomingCount = await _db.Bookings
                .Include(b => b.TripPackage)
                .CountAsync(b =>
                    b.UserId == user.Id &&
                    b.Status != "Cancelled" &&
                    b.TripPackage != null &&
                    b.TripPackage.StartDate.Date >= today);

            if (upcomingCount >= 3)
            {
                TempData["err"] = "You can book up to 3 upcoming trips only.";
                return RedirectToAction("Details", "Explore", new { id = tripId });
            }

            var rule = await _db.BookingRules.AsNoTracking().FirstOrDefaultAsync();

            await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                // Read trip inside transaction (fresh)
                var trip = await _db.TripPackages.FirstOrDefaultAsync(t => t.Id == tripId && t.IsVisible);
                if (trip == null)
                {
                    await tx.RollbackAsync();
                    return NotFound();
                }

                // Latest booking rule
                if (rule != null && rule.LatestBookingDaysBeforeStart > 0)
                {
                    var lastAllowed = trip.StartDate.Date.AddDays(-rule.LatestBookingDaysBeforeStart);
                    if (today > lastAllowed)
                    {
                        await tx.RollbackAsync();
                        TempData["err"] = "Booking is closed for this trip (too late).";
                        return RedirectToAction("Details", "Explore", new { id = tripId });
                    }
                }

                // ATOMIC decrement rooms in DB
                var affected = await _db.Database.ExecuteSqlInterpolatedAsync($@"
UPDATE TripPackages
SET AvailableRooms = AvailableRooms - 1
WHERE Id = {tripId} AND AvailableRooms > 0
");

                // No rooms -> waiting list
                if (affected == 0)
                {
                    await AddToWaitingList_NoSave(tripId, user);
                    await _db.SaveChangesAsync();
                    await tx.CommitAsync();

                    TempData["ok"] = "No rooms left. You were added to the waiting list ✅";
                    return RedirectToAction("Details", "Explore", new { id = tripId });
                }

                // Compute final price
                var paid = trip.FinalPrice;

                // Create booking
                var booking = new Booking
                {
                    TripPackageId = tripId,
                    UserId = user.Id,
                    CheckIn = trip.StartDate.Date,
                    CheckOut = trip.EndDate.Date,
                    CreatedAt = DateTime.UtcNow,
                    PricePaid = paid,
                    Status = "Confirmed"
                };

                _db.Bookings.Add(booking);

                // ✅ Admin notification (no BookingId to avoid DB changes)
                _db.AdminNotifications.Add(new AdminNotification
                {
                    Type = "BookingCreated",
                    TripPackageId = tripId,
                    UserEmail = user.Email ?? "",
                    Message = $"New booking created by {user.Email} for trip '{trip.Title}'. Rooms decreased by 1.",
                    CreatedAt = DateTime.UtcNow,
                    IsRead = false
                });

                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                TempData["ok"] = "Payment successful ✅ Booking confirmed!";
                return RedirectToAction(nameof(My));
            }
            catch
            {
                await tx.RollbackAsync();
                TempData["err"] = "Something went wrong while confirming the booking.";
                return RedirectToAction("Details", "Explore", new { id = tripId });
            }
        }

        // Cancel booking (returns room back)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var booking = await _db.Bookings
                .Include(b => b.TripPackage)
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == user.Id);

            if (booking == null)
            {
                TempData["err"] = "Booking not found.";
                return RedirectToAction(nameof(My));
            }

            if ((booking.Status ?? "") == "Cancelled")
            {
                TempData["err"] = "This booking is already cancelled.";
                return RedirectToAction(nameof(My));
            }

            var rule = await _db.BookingRules.AsNoTracking().FirstOrDefaultAsync();
            var today = DateTime.Today;

            if (rule != null && rule.CancellationAllowedDaysBeforeStart > 0)
            {
                var lastCancelDate = booking.CheckIn.Date.AddDays(-rule.CancellationAllowedDaysBeforeStart);
                if (today > lastCancelDate)
                {
                    TempData["err"] = "Cancellation is not allowed anymore for this trip.";
                    return RedirectToAction(nameof(My));
                }
            }

            booking.Status = "Cancelled";

            // Return room back atomically
            await _db.Database.ExecuteSqlInterpolatedAsync($@"
UPDATE TripPackages
SET AvailableRooms = AvailableRooms + 1
WHERE Id = {booking.TripPackageId}
");

            // ✅ Admin notification (NO BookingId)
            _db.AdminNotifications.Add(new AdminNotification
            {
                Type = "BookingCancelled",
                TripPackageId = booking.TripPackageId,
                UserEmail = user.Email ?? "",
                Message = $"Booking cancelled by {user.Email} for trip '{booking.TripPackage?.Title ?? ("Trip #" + booking.TripPackageId)}'. Room returned (+1).",
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            });

            await _db.SaveChangesAsync();

            TempData["ok"] = "Booking cancelled ✅ The room was returned.";
            return RedirectToAction(nameof(My));
        }

        // Helper: add user to waiting list (without SaveChanges here)
        private async Task AddToWaitingList_NoSave(int tripId, IdentityUser user)
        {
            var exists = await _db.WaitingListEntries
                .AnyAsync(x => x.TripPackageId == tripId && x.UserId == user.Id);

            if (exists) return;

            _db.WaitingListEntries.Add(new WaitingListEntry
            {
                TripPackageId = tripId,
                UserId = user.Id,
                UserEmail = user.Email ?? "",
                CreatedAt = DateTime.Now,
                Notified = false
            });
        }
    }
}
