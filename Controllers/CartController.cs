using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelAgencyApp.Data;
using TravelAgencyApp.Models;

namespace TravelAgencyApp.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public CartController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var items = await _db.CartItems
                .AsNoTracking()
                .Where(x => x.UserId == user.Id)
                .Include(x => x.TripPackage)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int tripId, string? returnUrl = null)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var trip = await _db.TripPackages
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == tripId && t.IsVisible);

            if (trip == null) return NotFound();

            var exists = await _db.CartItems
                .AnyAsync(x => x.UserId == user.Id && x.TripPackageId == tripId);

            if (!exists)
            {
                _db.CartItems.Add(new CartItem
                {
                    UserId = user.Id,
                    TripPackageId = tripId,
                    Quantity = 1,
                    CreatedAt = DateTime.Now
                });

                await _db.SaveChangesAsync();
            }
            TempData["ok"] = "Added to cart ✅";


            if (!string.IsNullOrWhiteSpace(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Cart");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var item = await _db.CartItems.FirstOrDefaultAsync(x => x.Id == id && x.UserId == user.Id);
            if (item != null)
            {
                _db.CartItems.Remove(item);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
