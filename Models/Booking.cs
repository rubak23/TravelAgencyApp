using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace TravelAgencyApp.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public int TripPackageId { get; set; }
        public TripPackage? TripPackage { get; set; }

        [Required]
        public string UserId { get; set; } = "";
        public IdentityUser? User { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime CheckIn { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime CheckOut { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "decimal(18,2)")]
        public decimal PricePaid { get; set; }

        // ✅ IMPORTANT: needed for cancel + “max 3 upcoming”
        [Required, StringLength(20)]
        public string Status { get; set; } = "Confirmed"; // Confirmed / Cancelled
    }
}
