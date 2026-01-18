using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TravelAgencyApp.Models
{
    public class City
    {
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string Name { get; set; } = "";

        [Required, StringLength(80)]
        public string Country { get; set; } = "";

        [Required, StringLength(30)]
        public string Category { get; set; } = ""; // Beach / Romantic / Family ...

        [StringLength(300)]
        public string ImageUrl { get; set; } = "";

        [StringLength(250)]
        public string ShortDescription { get; set; } = "";

        // Navigation
        public List<Hotel> Hotels { get; set; } = new();
    }
}
