using System;
using System.ComponentModel.DataAnnotations;

namespace TravelAgencyApp.Models
{
    public class HotelFeedback
    {
        public int Id { get; set; }

        [Required]
        public int TripPackageId { get; set; }   // because 1 hotel per trip now

        [Required]
        public string UserEmail { get; set; } = "";

        [Range(1, 5)]
        public int Stars { get; set; } = 5;

        [MaxLength(800)]
        public string Comment { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
