using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace soft20181_starter.Models
{
    public class EventBooking
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string UserEmail { get; set; } = string.Empty;

        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public int EventId { get; set; }

        public DateTime BookingDate { get; set; } = DateTime.UtcNow;

        [ForeignKey("EventId")]
        public TheEvent Event { get; set; } = null!;

        [ForeignKey("UserId")]
        public AppUser User { get; set; } = null!;
    }
}
