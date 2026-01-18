using System.ComponentModel.DataAnnotations;

namespace TravelAgencyApp.Models
{
    public class BookingRule
    {
        public int Id { get; set; } 

        [Range(0, 365)]
        public int LatestBookingDaysBeforeStart { get; set; } = 0;

        [Range(0, 365)]
        public int CancellationAllowedDaysBeforeStart { get; set; } = 0;

        [Range(0, 365)]
        public int ReminderDaysBeforeStart { get; set; } = 5;
    }
}
