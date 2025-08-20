using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using soft20181_starter.Models;

namespace soft20181_starter.Pages.Admin
{
    [Authorize(Roles = "Admin,Manager")]
    public class IndexModel : PageModel
    {
        private readonly EventAppDbContext _context;

        public IndexModel(EventAppDbContext context)
        {
            _context = context;
        }

        public int TotalEvents { get; set; }
        public int TotalBookings { get; set; }
        public int TotalUsers { get; set; }
        public int TotalFeaturedEvents { get; set; }
        public int TotalContactMessages { get; set; }
        public int RecentWeekBookings { get; set; }

        public async Task OnGetAsync()
        {
            TotalEvents = await _context.Events.CountAsync();
            TotalBookings = await _context.EventBookings.CountAsync();
            TotalUsers = await _context.Users.CountAsync();
            TotalFeaturedEvents = await _context.Events.CountAsync(e => e.IsFeatured);
            TotalContactMessages = await _context.Contacts.CountAsync();
            RecentWeekBookings = await _context.EventBookings.CountAsync(b => b.BookingDate >= DateTime.UtcNow.AddDays(-7));
        }
    }
}
