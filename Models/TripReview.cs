using System;
using System.ComponentModel.DataAnnotations;

namespace TravelAgencyApp.Models
{
    public class TripReview
    {
        public int Id { get; set; }

        public int TripPackageId { get; set; }

        [Required, StringLength(60)]
        public string Name { get; set; } = "";

        [Range(1, 5)]
        public int Rating { get; set; }

        [Required, StringLength(500)]
        public string Comment { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
