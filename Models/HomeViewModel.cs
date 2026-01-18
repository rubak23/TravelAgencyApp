using System;
using System.Collections.Generic;

namespace TravelAgencyApp.Models
{
    public class HomeViewModel
    {
        public List<CategoryCard> Categories { get; set; } = new();
        public List<TripPackage> FeaturedTrips { get; set; } = new();

        // ✅ Hero Search Model
        public HomeSearchModel Search { get; set; } = new();
    }

    public class HomeSearchModel
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? Stars { get; set; } // 3/4/5 or null = Any
    }

    public class CategoryCard
    {
        public string Key { get; set; } = "";
        public string Title { get; set; } = "";
        public string Subtitle { get; set; } = "";
        public string ImageUrl { get; set; } = "";
    }
}
