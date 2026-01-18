using System;
using System.ComponentModel.DataAnnotations;

namespace TravelAgencyApp.Models
{
    public class AdminNotification
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Type { get; set; } = ""; // BookingCreated / BookingCancelled / etc

        public int? TripPackageId { get; set; }

        [StringLength(200)]
        public string UserEmail { get; set; } = "";

        [StringLength(500)]
        public string Message { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsRead { get; set; } = false;
    }
}
