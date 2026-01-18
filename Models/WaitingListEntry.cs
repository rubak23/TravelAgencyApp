using System;
using System.ComponentModel.DataAnnotations;

namespace TravelAgencyApp.Models
{
    public class WaitingListEntry
    {
        public int Id { get; set; }

        [Required]
        public int TripPackageId { get; set; }
        public TripPackage? TripPackage { get; set; }

        [Required]
        public string UserId { get; set; } = "";

        [Required]
        public string UserEmail { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool Notified { get; set; } = false;

        public DateTime? NotifiedAt { get; set; }
    }
}
