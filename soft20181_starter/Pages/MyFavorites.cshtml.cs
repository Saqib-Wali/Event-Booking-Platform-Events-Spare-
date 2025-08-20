using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using soft20181_starter.Models;

namespace soft20181_starter.Pages
{
    public class MyFavoritesModel : PageModel
    {
        private readonly EventAppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public MyFavoritesModel(EventAppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<FavoriteEvent> Favorites { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            Favorites = await _context.FavoriteEvents
                .Include(f => f.Event)
                .Where(f => f.UserId == user.Id)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostRemoveAsync(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var favorite = await _context.FavoriteEvents
                .FirstOrDefaultAsync(f => f.EventId == id && f.UserId == user.Id);

            if (favorite != null)
            {
                _context.FavoriteEvents.Remove(favorite);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}
