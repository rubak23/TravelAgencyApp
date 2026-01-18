using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelAgencyApp.Data;
using TravelAgencyApp.Models;

namespace TravelAgencyApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            var today = DateTime.Today;

            ViewBag.TotalTrips = await _db.TripPackages.CountAsync();
            ViewBag.VisibleTrips = await _db.TripPackages.CountAsync(t => t.IsVisible);

            ViewBag.ActiveDiscounts = await _db.TripPackages.CountAsync(t =>
                t.DiscountPrice.HasValue &&
                t.DiscountUntil.HasValue &&
                t.DiscountUntil.Value.Date >= today
            );

            ViewBag.TodayBookings = await _db.Bookings.CountAsync(b =>
                b.Status == "Confirmed" && b.CreatedAt.Date == today);

            ViewBag.TodayCancellations = await _db.Bookings.CountAsync(b =>
                b.Status == "Cancelled" && b.CreatedAt.Date == today);

            ViewBag.LastNotifications = await _db.AdminNotifications
                .OrderByDescending(n => n.CreatedAt)
                .Take(5)
                .ToListAsync();

            ViewBag.UnreadCount = await _db.AdminNotifications.CountAsync(n => !n.IsRead);

            return View();
        }

        // =========================
        // ADMIN BOOKINGS
        // =========================
        public async Task<IActionResult> Bookings(int? tripId, string? status)
        {
            var q = _db.Bookings
                .Include(b => b.TripPackage)
                .Include(b => b.User)
                .OrderByDescending(b => b.CreatedAt)
                .AsQueryable();

            if (tripId.HasValue)
                q = q.Where(b => b.TripPackageId == tripId.Value);

            if (!string.IsNullOrWhiteSpace(status))
                q = q.Where(b => b.Status == status);

            var list = await q.ToListAsync();

            ViewBag.Trips = await _db.TripPackages
                .OrderByDescending(t => t.Id)
                .Select(t => new { t.Id, t.Title })
                .ToListAsync();

            ViewBag.SelectedTripId = tripId;
            ViewBag.SelectedStatus = status ?? "";

            return View(list);
        }

        // =========================
        // NOTIFICATIONS (ADMIN)
        // =========================
        public async Task<IActionResult> Notifications()
        {
            var list = await _db.AdminNotifications
                .OrderByDescending(n => n.CreatedAt)
                .Take(200)
                .ToListAsync();

            ViewBag.UnreadCount = await _db.AdminNotifications.CountAsync(n => !n.IsRead);
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkNotificationRead(int id)
        {
            var n = await _db.AdminNotifications.FirstOrDefaultAsync(x => x.Id == id);
            if (n != null)
            {
                n.IsRead = true;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Notifications));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllNotificationsRead()
        {
            var list = await _db.AdminNotifications.Where(x => !x.IsRead).ToListAsync();
            foreach (var n in list) n.IsRead = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Notifications));
        }

        // =========================
        // TRIPS CRUD
        // =========================
        public async Task<IActionResult> Trips()
        {
            var list = await _db.TripPackages
                .OrderByDescending(t => t.Id)
                .ToListAsync();

            return View(list);
        }

        public IActionResult Preview(int id)
        {
            return RedirectToAction("Details", "Explore", new { id });
        }

        [HttpGet]
        public async Task<IActionResult> ToggleVisible(int id)
        {
            var trip = await _db.TripPackages.FindAsync(id);
            if (trip == null) return NotFound();

            trip.IsVisible = !trip.IsVisible;
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Trips));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleVisibility(int id)
        {
            var trip = await _db.TripPackages.FindAsync(id);
            if (trip == null) return NotFound();

            trip.IsVisible = !trip.IsVisible;
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Trips));
        }

        [HttpGet]
        public IActionResult CreateTrip()
        {
            var model = new TripPackage
            {
                StartDate = DateTime.Today.AddDays(7),
                EndDate = DateTime.Today.AddDays(10),
                Nights = 3,
                IsVisible = true
            };
            return View(model);
        }

        // ✅ Upload supported here
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTrip(TripPackage model, IFormFile? mainImageFile, List<IFormFile>? galleryFiles)
        {
            if (!ModelState.IsValid) return View(model);

            if (!model.DiscountUntil.HasValue || model.DiscountUntil.Value.Date < DateTime.Today)
            {
                model.DiscountPrice = null;
                model.DiscountUntil = null;
            }

            var mainUrl = await SaveImageAsync(mainImageFile);
            if (!string.IsNullOrWhiteSpace(mainUrl))
                model.MainImageUrl = mainUrl;

            var galleryUrls = await SaveImagesAsync(galleryFiles);
            if (galleryUrls.Count > 0)
            {
                model.GalleryImagesCsv = string.Join(", ", galleryUrls);
            }

            _db.TripPackages.Add(model);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Trips));
        }

        [HttpGet]
        public async Task<IActionResult> EditTrip(int id)
        {
            var trip = await _db.TripPackages.FindAsync(id);
            if (trip == null) return NotFound();
            return View(trip);
        }

        // ✅ Upload supported here (replace main, append gallery)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTrip(TripPackage model, IFormFile? mainImageFile, List<IFormFile>? galleryFiles)
        {
            if (!ModelState.IsValid) return View(model);

            var trip = await _db.TripPackages.FindAsync(model.Id);
            if (trip == null) return NotFound();

            trip.Title = model.Title;
            trip.Country = model.Country;
            trip.Destination = model.Destination;
            trip.Category = model.Category;
            trip.PackageType = model.PackageType;
            trip.StartDate = model.StartDate;
            trip.EndDate = model.EndDate;
            trip.Nights = model.Nights;
            trip.PricePerPerson = model.PricePerPerson;

            trip.OldPrice = model.OldPrice;
            trip.DiscountPrice = model.DiscountPrice;
            trip.DiscountUntil = model.DiscountUntil;

            trip.AvailableRooms = model.AvailableRooms;
            trip.MinAge = model.MinAge;
            trip.Description = model.Description;

            trip.IsVisible = model.IsVisible;
            trip.CityId = model.CityId;

            if (!trip.DiscountUntil.HasValue || trip.DiscountUntil.Value.Date < DateTime.Today)
            {
                trip.DiscountPrice = null;
                trip.DiscountUntil = null;
            }

            var newMainUrl = await SaveImageAsync(mainImageFile);
            if (!string.IsNullOrWhiteSpace(newMainUrl))
                trip.MainImageUrl = newMainUrl;

            var existingGallery = new List<string>();
            if (!string.IsNullOrWhiteSpace(trip.GalleryImagesCsv))
            {
                existingGallery = trip.GalleryImagesCsv
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(x => x.Trim())
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .ToList();
            }

            var newGalleryUrls = await SaveImagesAsync(galleryFiles);
            foreach (var url in newGalleryUrls)
            {
                if (!existingGallery.Contains(url, StringComparer.OrdinalIgnoreCase))
                    existingGallery.Add(url);
            }

            trip.GalleryImagesCsv = existingGallery.Count == 0 ? null : string.Join(", ", existingGallery);

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Trips));
        }

        [HttpGet]
        public async Task<IActionResult> DeleteTrip(int id)
        {
            var trip = await _db.TripPackages.FirstOrDefaultAsync(t => t.Id == id);
            if (trip == null) return NotFound();
            return View(trip);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTripConfirmed(int id)
        {
            var trip = await _db.TripPackages.FindAsync(id);
            if (trip == null) return NotFound();

            _db.TripPackages.Remove(trip);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Trips));
        }

        // =========================
        // BOOKING RULES
        // =========================
        [HttpGet]
        public async Task<IActionResult> BookingRules()
        {
            var rule = await _db.BookingRules.FirstOrDefaultAsync();

            if (rule == null)
            {
                rule = new BookingRule();
                _db.BookingRules.Add(rule);
                await _db.SaveChangesAsync();
            }

            return View(rule);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookingRules(BookingRule model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var rule = await _db.BookingRules.FirstOrDefaultAsync();

            if (rule == null)
            {
                rule = new BookingRule
                {
                    LatestBookingDaysBeforeStart = model.LatestBookingDaysBeforeStart,
                    CancellationAllowedDaysBeforeStart = model.CancellationAllowedDaysBeforeStart,
                    ReminderDaysBeforeStart = model.ReminderDaysBeforeStart
                };

                _db.BookingRules.Add(rule);
            }
            else
            {
                rule.LatestBookingDaysBeforeStart = model.LatestBookingDaysBeforeStart;
                rule.CancellationAllowedDaysBeforeStart = model.CancellationAllowedDaysBeforeStart;
                rule.ReminderDaysBeforeStart = model.ReminderDaysBeforeStart;
            }

            await _db.SaveChangesAsync();
            TempData["ok"] = "Rules saved ✅";
            return RedirectToAction(nameof(BookingRules));
        }

        // =========================
        // WAITING LIST
        // =========================
        public async Task<IActionResult> WaitingList(int? tripId)
        {
            var q = _db.WaitingListEntries
                .Include(x => x.TripPackage)
                .OrderBy(x => x.TripPackageId)
                .ThenBy(x => x.CreatedAt)
                .AsQueryable();

            if (tripId.HasValue)
                q = q.Where(x => x.TripPackageId == tripId.Value);

            var list = await q.ToListAsync();

            ViewBag.Trips = await _db.TripPackages
                .OrderByDescending(t => t.Id)
                .Select(t => new { t.Id, t.Title })
                .ToListAsync();

            ViewBag.SelectedTripId = tripId;

            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NotifyNext(int tripId)
        {
            var trip = await _db.TripPackages.FirstOrDefaultAsync(t => t.Id == tripId);
            if (trip == null)
            {
                TempData["err"] = "Trip not found.";
                return RedirectToAction(nameof(WaitingList));
            }

            if (trip.AvailableRooms <= 0)
            {
                TempData["err"] = "No rooms available for this trip right now.";
                return RedirectToAction(nameof(WaitingList), new { tripId });
            }

            var next = await _db.WaitingListEntries
                .Where(x => x.TripPackageId == tripId && !x.Notified)
                .OrderBy(x => x.CreatedAt)
                .FirstOrDefaultAsync();

            if (next == null)
            {
                TempData["err"] = "No one is waiting for this trip.";
                return RedirectToAction(nameof(WaitingList), new { tripId });
            }

            next.Notified = true;
            next.NotifiedAt = DateTime.Now;

            // ✅ Keep log (admin side)
            _db.EmailLogs.Add(new EmailLog
            {
                ToEmail = next.UserEmail,
                Subject = "Room Available - Your Turn to Book",
                Body = $"A room is now available for trip #{trip.Id} ({trip.Title}). User notified: {next.UserEmail}",
                SentAt = DateTime.Now,
                TripPackageId = trip.Id
            });

            // ✅ NEW: Save a notification for the USER so it appears in their account
            _db.UserNotifications.Add(new UserNotification
            {
                UserEmail = next.UserEmail,
                TripPackageId = trip.Id,
                Title = "Room Available ✅",
                Message = $"A room is now available for '{trip.Title}'. Please book as soon as possible.",
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            });

            await _db.SaveChangesAsync();

            TempData["ok"] = $"Notified: {next.UserEmail} ✅";
            return RedirectToAction(nameof(WaitingList), new { tripId });
        }

        // =========================
        // USERS MANAGEMENT
        // =========================
        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users
                .OrderBy(u => u.Email)
                .ToListAsync();

            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserLock(string id)
        {
            if (string.IsNullOrEmpty(id))
                return RedirectToAction(nameof(Users));

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return RedirectToAction(nameof(Users));

            if (user.Email == "admin@travel.com")
                return RedirectToAction(nameof(Users));

            var isLocked = user.LockoutEnd.HasValue &&
                           user.LockoutEnd.Value > DateTimeOffset.UtcNow;

            if (isLocked)
                user.LockoutEnd = null;
            else
            {
                user.LockoutEnabled = true;
                user.LockoutEnd = DateTimeOffset.UtcNow.AddYears(100);
            }

            await _userManager.UpdateAsync(user);
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string id)
        {
            if (string.IsNullOrEmpty(id))
                return RedirectToAction(nameof(Users));

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return RedirectToAction(nameof(Users));

            if (user.Email == "admin@travel.com")
                return RedirectToAction(nameof(Users));

            await _userManager.DeleteAsync(user);
            return RedirectToAction(nameof(Users));
        }

        // =========================
        // IMAGE UPLOAD HELPERS
        // =========================
        private string EnsureTripsFolder()
        {
            var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "trips");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);
            return folder;
        }

        private static string SafeFileName(string fileName)
        {
            var name = Path.GetFileNameWithoutExtension(fileName);
            var ext = Path.GetExtension(fileName);

            name = string.Concat(name.Split(Path.GetInvalidFileNameChars()));
            name = name.Replace(" ", "-").Replace("_", "-").ToLowerInvariant();

            var stamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            return $"{name}-{stamp}{ext}".ToLowerInvariant();
        }

        private async Task<string?> SaveImageAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;

            var folder = EnsureTripsFolder();
            var safe = SafeFileName(file.FileName);
            var fullPath = Path.Combine(folder, safe);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return "/images/trips/" + safe;
        }

        private async Task<List<string>> SaveImagesAsync(List<IFormFile>? files)
        {
            var result = new List<string>();
            if (files == null || files.Count == 0) return result;

            foreach (var f in files)
            {
                var url = await SaveImageAsync(f);
                if (!string.IsNullOrWhiteSpace(url))
                    result.Add(url);
            }

            return result;
        }
    }
}
