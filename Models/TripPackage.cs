using System;
using System.ComponentModel.DataAnnotations;

namespace TravelAgencyApp.Models
{
    public class TripPackage
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Title { get; set; } = "";

        [Required, StringLength(60)]
        public string Country { get; set; } = "";

        [Required, StringLength(60)]
        public string Destination { get; set; } = "";

        [Required, StringLength(30)]
        public string Category { get; set; } = "";   // Beach / Family / Romantic ...

        [Required, StringLength(30)]
        public string PackageType { get; set; } = "Family"; // Family / Honeymoon / Adventure / Cruise / Luxury ...

        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Range(1, 60)]
        public int Nights { get; set; }

        [Range(0, 20000)]
        public decimal PricePerPerson { get; set; }

        // ✅ Discount
        [Range(0, 20000)]
        public decimal? OldPrice { get; set; }  

        [Range(0, 20000)]
        public decimal? DiscountPrice { get; set; } 

        public DateTime? DiscountUntil { get; set; } 

        // ✅ Rooms
        [Range(0, 1000)]
        public int AvailableRooms { get; set; } = 0;

        // ✅ Limits + Description
        [Range(0, 120)]
        public int? MinAge { get; set; } 

        [StringLength(2000)]
        public string? Description { get; set; }

        // ✅ Images
        [StringLength(300)]
        public string MainImageUrl { get; set; } = "";

        [StringLength(2000)]
        public string? GalleryImagesCsv { get; set; }

        // ✅ Visibility
        public bool IsVisible { get; set; } = true;

        public bool HasActiveDiscount =>
            DiscountPrice.HasValue &&
            DiscountUntil.HasValue &&
            DiscountUntil.Value.Date >= DateTime.Today;

        public decimal FinalPrice => HasActiveDiscount ? DiscountPrice!.Value : PricePerPerson;

        // ✅ Relations (City)
        public int? CityId { get; set; }
        public City? City { get; set; }

    }
}
