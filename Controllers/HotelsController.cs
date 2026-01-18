using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TravelAgencyApp.Data;
using TravelAgencyApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace TravelAgencyApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HotelsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HotelsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ Admin Hotels List (optional filter by CityId)
        public async Task<IActionResult> Index(int? cityId)
        {
            var q = _context.Hotels.Include(h => h.City).AsQueryable();

            if (cityId.HasValue)
                q = q.Where(h => h.CityId == cityId.Value);

            var list = await q
                .OrderBy(h => h.City!.Country)
                .ThenBy(h => h.City!.Name)
                .ThenByDescending(h => h.Stars)
                .ToListAsync();

            ViewBag.CityId = cityId;

            var cities = await _context.Cities
                .OrderBy(c => c.Country).ThenBy(c => c.Name)
                .Select(c => new { c.Id, Text = c.Country + " - " + c.Name })
                .ToListAsync();

            ViewBag.Cities = new SelectList(cities, "Id", "Text", cityId);

            return View(list);
        }

        // GET: Hotels/Create
        public async Task<IActionResult> Create(int? cityId)
        {
            await FillCitiesDropDownAsync(cityId);
            return View(new Hotel { CityId = cityId ?? 0, Stars = 4, AvailableRooms = 10 });
        }

        // POST: Hotels/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("CityId,Name,Stars,PricePerNight,AvailableRooms,LocationText,Description")]
            Hotel hotel,
            IFormFile? MainImage,
            List<IFormFile>? GalleryImages
        )
        {
            if (MainImage == null || MainImage.Length == 0)
                ModelState.AddModelError("MainImage", "Hotel main image is required.");

            if (hotel.CityId <= 0)
                ModelState.AddModelError("CityId", "Please select a city.");

            if (!ModelState.IsValid)
            {
                await FillCitiesDropDownAsync(hotel.CityId);
                return View(hotel);
            }

            // upload main
            hotel.ImageUrl = await SaveHotelImageAsync(MainImage!);

            // upload gallery (optional)
            var galleryUrls = new List<string>();
            if (GalleryImages != null)
            {
                foreach (var f in GalleryImages.Where(x => x != null && x.Length > 0))
                {
                    var url = await SaveHotelImageAsync(f);
                    galleryUrls.Add(url);
                }
            }

            // store csv
            hotel.GalleryImagesCsv = galleryUrls.Count > 0 ? string.Join(",", galleryUrls) : null;

            _context.Hotels.Add(hotel);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Hotel created successfully!";
            return RedirectToAction(nameof(Index), new { cityId = hotel.CityId });
        }

        // GET: Hotels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var hotel = await _context.Hotels.FindAsync(id);
            if (hotel == null) return NotFound();

            await FillCitiesDropDownAsync(hotel.CityId);
            ViewBag.GalleryList = ParseCsv(hotel.GalleryImagesCsv);
            return View(hotel);
        }

        // POST: Hotels/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,CityId,Name,Stars,PricePerNight,AvailableRooms,LocationText,Description,ImageUrl,GalleryImagesCsv")]
            Hotel hotel,
            IFormFile? MainImage,
            List<IFormFile>? GalleryImages
        )
        {
            if (id != hotel.Id) return NotFound();

            if (hotel.CityId <= 0)
                ModelState.AddModelError("CityId", "Please select a city.");

            if (!ModelState.IsValid)
            {
                await FillCitiesDropDownAsync(hotel.CityId);
                ViewBag.GalleryList = ParseCsv(hotel.GalleryImagesCsv);
                return View(hotel);
            }

            var old = await _context.Hotels.AsNoTracking().FirstOrDefaultAsync(h => h.Id == id);
            if (old == null) return NotFound();

            // main image replace
            if (MainImage != null && MainImage.Length > 0)
            {
                var newUrl = await SaveHotelImageAsync(MainImage);
                DeleteHotelImageFile(old.ImageUrl);
                hotel.ImageUrl = newUrl;
            }
            else
            {
                hotel.ImageUrl = old.ImageUrl;
            }

            // gallery: ADD new images (keeps old)
            var current = ParseCsv(old.GalleryImagesCsv);
            if (GalleryImages != null)
            {
                foreach (var f in GalleryImages.Where(x => x != null && x.Length > 0))
                {
                    var url = await SaveHotelImageAsync(f);
                    current.Add(url);
                }
            }

            hotel.GalleryImagesCsv = current.Count > 0 ? string.Join(",", current) : null;

            _context.Update(hotel);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Hotel updated successfully!";
            return RedirectToAction(nameof(Index), new { cityId = hotel.CityId });
        }

        // GET: Hotels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var hotel = await _context.Hotels.Include(h => h.City)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hotel == null) return NotFound();

            return View(hotel);
        }

        // POST: Hotels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hotel = await _context.Hotels.FindAsync(id);
            if (hotel == null) return RedirectToAction(nameof(Index));

            // delete main
            DeleteHotelImageFile(hotel.ImageUrl);

            // delete gallery
            foreach (var url in ParseCsv(hotel.GalleryImagesCsv))
                DeleteHotelImageFile(url);

            _context.Hotels.Remove(hotel);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Hotel deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Hotels/Details/5 (Admin)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var hotel = await _context.Hotels.Include(h => h.City)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hotel == null) return NotFound();

            ViewBag.GalleryList = ParseCsv(hotel.GalleryImagesCsv);
            return View(hotel);
        }

        // ================= Helpers =================

        private async Task FillCitiesDropDownAsync(int? selectedCityId = null)
        {
            var cities = await _context.Cities
                .OrderBy(c => c.Country).ThenBy(c => c.Name)
                .Select(c => new { c.Id, Text = c.Country + " - " + c.Name })
                .ToListAsync();

            ViewBag.Cities = new SelectList(cities, "Id", "Text", selectedCityId);
        }

        private static List<string> ParseCsv(string? csv)
        {
            if (string.IsNullOrWhiteSpace(csv)) return new List<string>();
            return csv.Split(',', StringSplitOptions.RemoveEmptyEntries)
                      .Select(x => x.Trim())
                      .Where(x => !string.IsNullOrWhiteSpace(x))
                      .Distinct()
                      .ToList();
        }

        private async Task<string> SaveHotelImageAsync(IFormFile file)
        {
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "hotels");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = Path.GetFileNameWithoutExtension(file.FileName);
            var ext = Path.GetExtension(file.FileName);
            var safeName = string.Join("_", fileName.Split(Path.GetInvalidFileNameChars()));
            var unique = $"{safeName}_{Guid.NewGuid().ToString().Substring(0, 8)}{ext}";
            var filePath = Path.Combine(uploadsFolder, unique);

            using (var fs = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fs);
            }

            return $"/images/hotels/{unique}";
        }

        private void DeleteHotelImageFile(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl)) return;
            if (!imageUrl.StartsWith("/images/hotels/")) return;

            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", imageUrl.TrimStart('/'));
            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }
    }
}
