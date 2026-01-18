using System;

namespace TravelAgencyApp.Models
{
    public class EmailLog
    {
        public int Id { get; set; }
        public string ToEmail { get; set; } = "";
        public string Subject { get; set; } = "";
        public string Body { get; set; } = "";
        public DateTime SentAt { get; set; } = DateTime.Now;

        public int? TripPackageId { get; set; }
    }
}
