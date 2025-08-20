using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using soft20181_starter.Models;

namespace soft20181_starter.Pages.Admin
{
    public class ManageEventsModel : PageModel
    {
        private readonly EventAppDbContext _context;

        public ManageEventsModel(EventAppDbContext context)
        {
            _context = context;
        }

        public List<TheEvent> Events { get; set; } = new();

        public async Task OnGetAsync()
        {
            Events = await _context.Events.ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev != null)
            {
                _context.Events.Remove(ev);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleFeaturedAsync(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
                return NotFound();

            ev.IsFeatured = !ev.IsFeatured;
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}
