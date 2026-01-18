using System;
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
    public class TripPackagesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TripPackagesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ Auto-create/update City based on Trip (so Luxury Cities تظهر كل المدن)
        private async Task EnsureCityForTripAsync(TripPackage trip)
        {
            var city = await _context.Cities
                .FirstOrDefaultAsync(c => c.Name == trip.Destination && c.Country == trip.Country);

            if (city == null)
            {
                city = new City
                {
                    Name = trip.Destination,
                    Country = trip.Country,
                    Category = trip.Category,
                    ImageUrl = string.IsNullOrWhiteSpace(trip.MainImageUrl) ? "/images/trips/default.jpg" : trip.MainImageUrl,
                    ShortDescription = !string.IsNullOrWhiteSpace(trip.Description)
                        ? (trip.Description.Length > 180 ? trip.Description.Substring(0, 180) + "..." : trip.Description)
                        : "Explore this destination."
                };

                _context.Cities.Add(city);
            }
            else
            {
                city.Category = trip.Category;

                if (string.IsNullOrWhiteSpace(city.ImageUrl) || city.ImageUrl.Contains("default"))
                    city.ImageUrl = string.IsNullOrWhiteSpace(trip.MainImageUrl) ? city.ImageUrl : trip.MainImageUrl;

                if (string.IsNullOrWhiteSpace(city.ShortDescription) && !string.IsNullOrWhiteSpace(trip.Description))
                    city.ShortDescription = trip.Description.Length > 180 ? trip.Description.Substring(0, 180) + "..." : trip.Description;
            }

            await _context.SaveChangesAsync();
        }

        // GET: TripPackages (Admin Panel)
        public async Task<IActionResult> Index(string? category)
        {
            var query = _context.TripPackages.AsQueryable();

            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(t => t.Category == category);

            var list = await query
                .OrderByDescending(t => t.Id)
                .ToListAsync();

            var categories = await _context.TripPackages
                .Select(t => t.Category)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            ViewBag.Categories = categories;
            ViewBag.SelectedCategory = category;

            return View(list);
        }

        // GET: TripPackages/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var trip = await _context.TripPackages.FirstOrDefaultAsync(m => m.Id == id);
            if (trip == null) return NotFound();
            return View(trip);
        }

        // GET: TripPackages/Create
        public IActionResult Create() => View();

        // POST: TripPackages/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Id,Title,Country,Destination,Category,PackageType,StartDate,EndDate,Nights,PricePerPerson,OldPrice,DiscountPrice,DiscountUntil,AvailableRooms,MinAge,Description,IsVisible")]
            TripPackage trip,
            IFormFile? MainImage)
        {
            if (trip.DiscountUntil.HasValue && trip.DiscountUntil.Value.Date > DateTime.Today.AddDays(7).Date)
                ModelState.AddModelError("DiscountUntil", "Discount can be active for a maximum of one week.");

            // Upload image
            if (MainImage != null && MainImage.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "trips");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = Path.GetFileNameWithoutExtension(MainImage.FileName);
                var extension = Path.GetExtension(MainImage.FileName);
                var uniqueFileName = $"{fileName}_{Guid.NewGuid().ToString().Substring(0, 8)}{extension}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                    await MainImage.CopyToAsync(fileStream);

                trip.MainImageUrl = $"/images/trips/{uniqueFileName}";
            }
            else
            {
                trip.MainImageUrl = "/images/trips/default.jpg";
            }

            if (!ModelState.IsValid)
                return View(trip);

            _context.Add(trip);
            await _context.SaveChangesAsync();

            // ✅ THIS is the important part:
            await EnsureCityForTripAsync(trip);

            TempData["Success"] = "Trip created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: TripPackages/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var trip = await _context.TripPackages.FindAsync(id);
            if (trip == null) return NotFound();
            return View(trip);
        }

        // POST: TripPackages/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Title,Country,Destination,Category,PackageType,StartDate,EndDate,Nights,PricePerPerson,OldPrice,DiscountPrice,DiscountUntil,AvailableRooms,MinAge,Description,MainImageUrl,IsVisible")]
            TripPackage trip,
            IFormFile? MainImage)
        {
            if (id != trip.Id) return NotFound();

            if (trip.DiscountUntil.HasValue && trip.DiscountUntil.Value.Date > DateTime.Today.AddDays(7).Date)
                ModelState.AddModelError("DiscountUntil", "Discount can be active for a maximum of one week.");

            // Upload image (optional)
            if (MainImage != null && MainImage.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "trips");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = Path.GetFileNameWithoutExtension(MainImage.FileName);
                var extension = Path.GetExtension(MainImage.FileName);
                var uniqueFileName = $"{fileName}_{Guid.NewGuid().ToString().Substring(0, 8)}{extension}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                    await MainImage.CopyToAsync(fileStream);

                // delete old image
                if (!string.IsNullOrEmpty(trip.MainImageUrl) && trip.MainImageUrl != "/images/trips/default.jpg")
                {
                    var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", trip.MainImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldImagePath))
                        System.IO.File.Delete(oldImagePath);
                }

                trip.MainImageUrl = $"/images/trips/{uniqueFileName}";
            }

            if (!ModelState.IsValid)
                return View(trip);

            try
            {
                _context.Update(trip);
                await _context.SaveChangesAsync();

                // ✅ update city too
                await EnsureCityForTripAsync(trip);

                TempData["Success"] = "Trip updated successfully!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.TripPackages.AnyAsync(e => e.Id == trip.Id))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: TripPackages/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var trip = await _context.TripPackages.FirstOrDefaultAsync(m => m.Id == id);
            if (trip == null) return NotFound();
            return View(trip);
        }

        // POST: TripPackages/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var trip = await _context.TripPackages.FindAsync(id);

            if (trip != null)
            {
                if (!string.IsNullOrEmpty(trip.MainImageUrl) && trip.MainImageUrl != "/images/trips/default.jpg")
                {
                    var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", trip.MainImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                        System.IO.File.Delete(imagePath);
                }

                _context.TripPackages.Remove(trip);
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Trip deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
