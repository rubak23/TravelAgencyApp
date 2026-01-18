using System.ComponentModel.DataAnnotations;

namespace TravelAgencyApp.Models
{
    public class Hotel
    {
        public int Id { get; set; }

        public int CityId { get; set; }
        public City? City { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; } = "";

        [Range(1, 5)]
        public int Stars { get; set; } = 3;

        [Range(0, 20000)]
        public decimal PricePerNight { get; set; }

        [Range(0, 2000)]
        public int AvailableRooms { get; set; } = 0;

        // Main image
        [StringLength(300)]
        public string ImageUrl { get; set; } = "";

        // ✅ Gallery images as CSV ("/images/hotels/x.jpg,/images/hotels/y.jpg,...")
        [StringLength(2000)]
        public string? GalleryImagesCsv { get; set; }

        [StringLength(200)]
        public string LocationText { get; set; } = "";

        [StringLength(2000)]
        public string Description { get; set; } = "";
    }
}
