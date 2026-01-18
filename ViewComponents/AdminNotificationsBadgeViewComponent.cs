using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelAgencyApp.Data;

namespace TravelAgencyApp.ViewComponents
{
    public class AdminNotificationsBadgeViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _db;

        public AdminNotificationsBadgeViewComponent(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var unread = await _db.AdminNotifications.CountAsync(n => !n.IsRead);
            return View(unread); 
        }
    }
}
