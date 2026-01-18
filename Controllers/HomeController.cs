using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelAgencyApp.Data;
using TravelAgencyApp.Models;

namespace TravelAgencyApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;

        public HomeController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(DateTime? from, DateTime? to, decimal? maxPrice, int? stars)
        {
            var vm = new HomeViewModel
            {
                Categories = new List<CategoryCard>
                {
                    new CategoryCard { Key="Beach",        Title="Beach Destinations",        Subtitle="Discover stunning coastal paradises", ImageUrl="/images/categories/beach.jpg" },
                    new CategoryCard { Key="Family",       Title="Family Trips",              Subtitle="Fun for everyone",                     ImageUrl="/images/categories/family.jpg" },
                    new CategoryCard { Key="Romantic",     Title="Romantic Getaways",         Subtitle="Couples & memories",                   ImageUrl="/images/categories/romantic.jpg" },
                    new CategoryCard { Key="Cheap",        Title="Budget Picks",              Subtitle="Save & travel more",                   ImageUrl="/images/categories/cheap.jpg" },
                    new CategoryCard { Key="Adventure",    Title="Adventure Trips",           Subtitle="Thrills & exploration",                ImageUrl="/images/categories/adventure.jpg" },
                    new CategoryCard { Key="Luxury",       Title="Luxury Escapes",            Subtitle="Premium & exclusive",                  ImageUrl="/images/categories/luxury.jpg" },
                    new CategoryCard { Key="LastMinute",   Title="Last Minute",               Subtitle="Pack today, go tomorrow",              ImageUrl="/images/categories/lastminute.jpg" },
                    new CategoryCard { Key="AllInclusive", Title="All Inclusive",             Subtitle="Everything covered",                   ImageUrl="/images/categories/allinclusive.jpg" },
                },

                Search = new HomeSearchModel
                {
                    From = from,
                    To = to,
                    MaxPrice = maxPrice,
                    Stars = stars
                },

                FeaturedTrips = await _db.TripPackages
                    .AsNoTracking()
                    .Where(t => t.IsVisible)
                    .OrderBy(t => t.Category)
                    .ThenBy(t => t.Destination)
                    .ThenBy(t => t.Title)
                    .ToListAsync()
            };

            return View(vm);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
