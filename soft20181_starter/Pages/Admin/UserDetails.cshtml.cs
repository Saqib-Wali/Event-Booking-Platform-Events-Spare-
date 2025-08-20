using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using soft20181_starter.Models;

namespace soft20181_starter.Pages.Admin
{
    public class UserDetailsModel : PageModel
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserDetailsModel(UserManager<AppUser> userManager,
                                RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public AppUser CurrentUser { get; set; } = null!;

        // The roles the user currently has
        public IList<string> UserRoles { get; set; } = new List<string>();

        // All roles in the system
        public IList<string> AllRoles { get; set; } = new List<string>();

        // For password reset
        [BindProperty]
        public string NewPassword { get; set; }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            // Find the user by ID
            CurrentUser = await _userManager.FindByIdAsync(id);
            if (CurrentUser == null)
            {
                return NotFound();
            }

            // Get all roles in the system
            AllRoles = _roleManager.Roles.Select(r => r.Name).ToList();

            // Get the roles for this user
            UserRoles = await _userManager.GetRolesAsync(CurrentUser);

            return Page();
        }

        // Handler to update the roles
        public async Task<IActionResult> OnPostUpdateRolesAsync(string id, List<string> selectedRoles)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            //  Find the user
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            //  Get current roles
            var currentRoles = await _userManager.GetRolesAsync(user);

            //  Remove user from all current roles
            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded)
            {

            }

            // Add user to the selected roles
            if (selectedRoles != null && selectedRoles.Any())
            {
                var addResult = await _userManager.AddToRolesAsync(user, selectedRoles);
                if (!addResult.Succeeded)
                {
                }
            }

            return RedirectToPage(new { id = user.Id });
        }

        // Handler to reset the user password
        public async Task<IActionResult> OnPostResetPasswordAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(NewPassword))
            {
                ModelState.AddModelError(string.Empty, "Password cannot be empty.");
                await LoadUserAndRoles(user);
                return Page();
            }

            // Generate a password reset token
            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);

            // Reset the password
            var resetResult = await _userManager.ResetPasswordAsync(user, resetToken, NewPassword);
            if (!resetResult.Succeeded)
            {
                foreach (var error in resetResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                await LoadUserAndRoles(user);
                return Page();
            }

            TempData["SuccessMessage"] = "Password reset successfully.";

            return RedirectToPage(new { id = user.Id });
        }

        // Helper method to reload user & roles in case of error
        private async Task LoadUserAndRoles(AppUser user)
        {
            CurrentUser = user;
            AllRoles = _roleManager.Roles.Select(r => r.Name).ToList();
            UserRoles = await _userManager.GetRolesAsync(user);
        }
    }
}
