using System;
using System.Collections.Generic;

namespace TravelAgencyApp.Models
{
    public class TripSearchVM
    {
        // input
        public string? Q { get; set; }                 // search text
        public string? Country { get; set; }
        public string? Destination { get; set; }
        public string? Category { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public bool DiscountOnly { get; set; }
        public string? Sort { get; set; }              // price_asc, price_desc, date_asc, date_desc, category, popular

        // output
        public List<string> Countries { get; set; } = new();
        public List<string> Destinations { get; set; } = new();
        public List<string> Categories { get; set; } = new();

        public List<TripPackage> Trips { get; set; } = new();
    }
}
