using System;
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
    public class HotelFeedbackController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public HotelFeedbackController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int tripPackageId, int stars, string? comment)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var email = (user.Email ?? "").Trim().ToLower();

            var tripExists = await _db.TripPackages.AnyAsync(t => t.Id == tripPackageId && t.IsVisible);
            if (!tripExists) return NotFound();

            // منع تكرار نفس المستخدم لنفس الرحلة
            var already = await _db.HotelFeedbacks.AnyAsync(f =>
                f.TripPackageId == tripPackageId &&
                (f.UserEmail ?? "").Trim().ToLower() == email);

            if (already)
            {
                TempData["err"] = "You already left feedback for this hotel.";
                return RedirectToAction("Details", "Explore", new { id = tripPackageId });
            }

            if (stars < 1) stars = 1;
            if (stars > 5) stars = 5;

            comment = (comment ?? "").Trim();
            if (comment.Length > 800) comment = comment.Substring(0, 800);

            _db.HotelFeedbacks.Add(new HotelFeedback
            {
                TripPackageId = tripPackageId,
                UserEmail = email,
                Stars = stars,
                Comment = comment,
                CreatedAt = DateTime.Now
            });

            await _db.SaveChangesAsync();
            TempData["ok"] = "Feedback added ✅";
            return RedirectToAction("Details", "Explore", new { id = tripPackageId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int tripId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var email = (user.Email ?? "").Trim().ToLower();

            var fb = await _db.HotelFeedbacks.FirstOrDefaultAsync(f =>
                f.Id == id &&
                f.TripPackageId == tripId &&
                (f.UserEmail ?? "").Trim().ToLower() == email);

            if (fb != null)
            {
                _db.HotelFeedbacks.Remove(fb);
                await _db.SaveChangesAsync();
                TempData["ok"] = "Feedback deleted ✅";
            }

            return RedirectToAction("Details", "Explore", new { id = tripId });
        }
    }
}
