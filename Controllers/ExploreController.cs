using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelAgencyApp.Data;
using TravelAgencyApp.Models;

namespace TravelAgencyApp.Controllers
{
    public class ExploreController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ExploreController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> CategoryCities(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                return RedirectToAction(nameof(Index));

            category = category.Trim();

            var cities = await _context.Cities
                .Where(c => c.Category != null && c.Category.Trim().ToLower() == category.ToLower())
                .OrderBy(c => c.Country).ThenBy(c => c.Name)
                .ToListAsync();

            var cityIds = cities.Select(c => c.Id).ToList();

            var tripMap = await _context.TripPackages
                .Where(t => t.IsVisible && t.CityId.HasValue && cityIds.Contains(t.CityId.Value))
                .GroupBy(t => t.CityId!.Value)
                .Select(g => new { CityId = g.Key, TripId = g.OrderByDescending(x => x.Id).First().Id })
                .ToDictionaryAsync(x => x.CityId, x => x.TripId);

            ViewBag.Category = category;
            ViewBag.TripMap = tripMap;

            return View(cities);
        }

        public async Task<IActionResult> City(int id, DateTime? checkIn, DateTime? checkOut, int? stars, decimal? maxPrice)
        {
            var city = await _context.Cities
                .Include(c => c.Hotels)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (city == null) return NotFound();

            var hotelsQ = city.Hotels.AsQueryable();

            if (stars.HasValue && stars.Value >= 1 && stars.Value <= 5)
                hotelsQ = hotelsQ.Where(h => h.Stars == stars.Value);

            if (maxPrice.HasValue)
                hotelsQ = hotelsQ.Where(h => h.PricePerNight <= maxPrice.Value);

            hotelsQ = hotelsQ.Where(h => h.AvailableRooms > 0);

            var hotels = hotelsQ
                .OrderByDescending(h => h.Stars)
                .ThenBy(h => h.PricePerNight)
                .ToList();

            ViewBag.CityName = city.Name;
            ViewBag.Country = city.Country;
            ViewBag.CityImage = city.ImageUrl;
            ViewBag.CityDesc = city.ShortDescription;

            ViewBag.CheckIn = checkIn?.ToString("yyyy-MM-dd");
            ViewBag.CheckOut = checkOut?.ToString("yyyy-MM-dd");
            ViewBag.Stars = stars;
            ViewBag.MaxPrice = maxPrice;

            ViewBag.CityId = id;
            return View(hotels);
        }

        public async Task<IActionResult> Index(
            string? category,
            DateTime? checkIn,
            DateTime? checkOut,
            decimal? maxPrice,
            int? stars,
            string? sort = "popular"
        )
        {
            var today = DateTime.Today;

            var baseQuery = _context.TripPackages
                .AsNoTracking()
                .Where(t => t.IsVisible);

            var query = baseQuery.Select(t => new
            {
                Trip = t,
                FinalPriceSql =
                    (t.DiscountPrice.HasValue && t.DiscountUntil.HasValue && t.DiscountUntil.Value.Date >= today)
                        ? t.DiscountPrice.Value
                        : t.PricePerPerson
            });

            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(x => x.Trip.Category == category);

            if (maxPrice.HasValue)
                query = query.Where(x => x.FinalPriceSql <= maxPrice.Value);

            if (checkIn.HasValue)
                query = query.Where(x => x.Trip.StartDate.Date >= checkIn.Value.Date);

            if (checkOut.HasValue)
                query = query.Where(x => x.Trip.EndDate.Date <= checkOut.Value.Date);

            if (stars.HasValue && stars.Value >= 1 && stars.Value <= 5)
            {
                query = query.Where(x =>
                    x.Trip.CityId.HasValue &&
                    _context.Hotels.Any(h =>
                        h.CityId == x.Trip.CityId.Value &&
                        h.Stars == stars.Value &&
                        h.AvailableRooms > 0
                    )
                );
            }

            sort = (sort ?? "popular").ToLowerInvariant();
            query = sort switch
            {
                "price_asc" => query.OrderBy(x => x.FinalPriceSql),
                "price_desc" => query.OrderByDescending(x => x.FinalPriceSql),
                "date_asc" => query.OrderBy(x => x.Trip.StartDate),
                "date_desc" => query.OrderByDescending(x => x.Trip.StartDate),
                _ => query.OrderByDescending(x => x.Trip.Id)
            };

            var categories = await _context.TripPackages
                .AsNoTracking()
                .Where(t => t.IsVisible)
                .Select(t => t.Category)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            ViewBag.Categories = categories;

            ViewBag.SelectedCategory = category;
            ViewBag.CheckIn = checkIn?.ToString("yyyy-MM-dd");
            ViewBag.CheckOut = checkOut?.ToString("yyyy-MM-dd");
            ViewBag.MaxPrice = maxPrice;
            ViewBag.Stars = stars;
            ViewBag.Sort = sort;

            var list = await query.Select(x => x.Trip).ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var trip = await _context.TripPackages
                .FirstOrDefaultAsync(t => t.Id == id && t.IsVisible);

            if (trip == null)
                return NotFound();

            var reviews = await _context.TripReviews
                .AsNoTracking()
                .Where(r => r.TripPackageId == id)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            ViewBag.Reviews = reviews;
            ViewBag.ReviewCount = reviews.Count;
            ViewBag.AvgRating = reviews.Count > 0 ? reviews.Average(r => r.Rating) : 0.0;

            return View(trip);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int tripId, string name, int rating, string comment, string? returnUrl = null)
        {
            var tripExists = await _context.TripPackages.AnyAsync(t => t.Id == tripId && t.IsVisible);
            if (!tripExists) return NotFound();

            name = (name ?? "").Trim();
            comment = (comment ?? "").Trim();

            if (string.IsNullOrWhiteSpace(name) || name.Length < 2)
            {
                TempData["err"] = "Please enter your name.";
                return RedirectToAction(nameof(Details), new { id = tripId, returnUrl });
            }

            if (rating < 1 || rating > 5)
            {
                TempData["err"] = "Rating must be between 1 and 5.";
                return RedirectToAction(nameof(Details), new { id = tripId, returnUrl });
            }

            if (string.IsNullOrWhiteSpace(comment) || comment.Length < 5)
            {
                TempData["err"] = "Please write a short comment.";
                return RedirectToAction(nameof(Details), new { id = tripId, returnUrl });
            }

            _context.TripReviews.Add(new TripReview
            {
                TripPackageId = tripId,
                Name = name,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();

            TempData["ok"] = "Thanks! Your review was added.";
            return RedirectToAction(nameof(Details), new { id = tripId, returnUrl });
        }



        // ============================
        // ✅ JOIN WAITING LIST (POST)
        // ============================
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> JoinWaitingList(int tripId)
        {
            var trip = await _context.TripPackages
                .FirstOrDefaultAsync(t => t.Id == tripId && t.IsVisible);

            if (trip == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // ✅ if rooms available -> tell user to book instead
            if (trip.AvailableRooms > 0)
            {
                TempData["err"] = "Rooms are available. You can book now.";
                return RedirectToAction(nameof(Details), new { id = tripId });
            }

            // ✅ prevent duplicates
            var exists = await _context.WaitingListEntries
                .AnyAsync(x => x.TripPackageId == tripId && x.UserId == user.Id);

            if (exists)
            {
                TempData["ok"] = "You are already in the waiting list ✅";
                return RedirectToAction(nameof(Details), new { id = tripId });
            }

            _context.WaitingListEntries.Add(new WaitingListEntry
            {
                TripPackageId = tripId,
                UserId = user.Id,
                UserEmail = user.Email ?? "",
                CreatedAt = DateTime.Now,
                Notified = false
            });

            await _context.SaveChangesAsync();

            TempData["ok"] = "Added to waiting list ✅ We will notify you when a room is available.";
            return RedirectToAction(nameof(Details), new { id = tripId });
        }
    }
}
