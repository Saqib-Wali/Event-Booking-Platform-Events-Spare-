using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace soft20181_starter.Models
{
    public class AppUser : IdentityUser
    {
        [Required(ErrorMessage = "First name is required.")]
        public required string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        public required string LastName { get; set; } = string.Empty;
    }
}
