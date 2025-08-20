using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using soft20181_starter.Models;

namespace soft20181_starter.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class ManageUsersModel : PageModel
    {
        private readonly UserManager<AppUser> _userManager;

        public ManageUsersModel(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        // This property holds each user plus their roles
        public List<(AppUser User, IList<string> Roles)> UsersWithRoles { get; set; }

        // Make the method async to call GetRolesAsync
        public async Task OnGetAsync()
        {
            // Get all users from the database
            var allUsers = _userManager.Users.ToList();

            // Initialize the list of (User, Roles) tuples
            UsersWithRoles = new List<(AppUser, IList<string>)>();

            // For each user, retrieve their roles
            foreach (var user in allUsers)
            {
                var roles = await _userManager.GetRolesAsync(user);
                UsersWithRoles.Add((user, roles));
            }
        }
    }
}