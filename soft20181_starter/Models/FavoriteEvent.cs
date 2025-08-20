using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace soft20181_starter.Models
{
    public class FavoriteEvent
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public int EventId { get; set; }

        [ForeignKey("UserId")]
        public AppUser User { get; set; } = null!;

        [ForeignKey("EventId")]
        public TheEvent Event { get; set; } = null!;
    }
}
