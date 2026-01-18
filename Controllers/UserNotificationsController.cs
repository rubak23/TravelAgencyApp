using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelAgencyApp.Data;

namespace TravelAgencyApp.Controllers
{
    [Authorize]
    public class UserNotificationsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public UserNotificationsController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // ✅ /UserNotifications
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var email = (user.Email ?? "").Trim().ToLower();

            var list = await _db.UserNotifications
                .AsNoTracking()
                .Where(n => (n.UserEmail ?? "").Trim().ToLower() == email)
                .OrderByDescending(n => n.CreatedAt)
                .Take(200)
                .ToListAsync();

            ViewBag.UnreadCount = list.Count(n => !n.IsRead);
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkRead(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var email = (user.Email ?? "").Trim().ToLower();

            var n = await _db.UserNotifications.FirstOrDefaultAsync(x =>
                x.Id == id &&
                (x.UserEmail ?? "").Trim().ToLower() == email
            );

            if (n != null)
            {
                n.IsRead = true;
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllRead()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var email = (user.Email ?? "").Trim().ToLower();

            var list = await _db.UserNotifications
                .Where(n => !n.IsRead && (n.UserEmail ?? "").Trim().ToLower() == email)
                .ToListAsync();

            foreach (var n in list) n.IsRead = true;
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
