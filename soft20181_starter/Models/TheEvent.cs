using System.ComponentModel.DataAnnotations;

namespace soft20181_starter.Models
{
    public class TheEvent
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Price { get; set; } = string.Empty;

        [Display(Name = "Date & Time")]
        public string DateTime { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        [Display(Name = "Image")]
        public string? Image { get; set; }

        public string Description { get; set; } = string.Empty;

        [Display(Name = "Max Attendees")]
        [Range(10, int.MaxValue, ErrorMessage = "Max Attendees must be at least 10.")]
        public int MaxAttendees { get; set; }

        [Display(Name = "Current Attendees")]
        public int CurrentAttendees { get; set; } = 0;

        [Display(Name = "Featured Event")]
        public bool IsFeatured { get; set; } = false;
    }
}
