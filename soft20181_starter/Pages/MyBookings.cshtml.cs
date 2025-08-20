using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using soft20181_starter.Models;

namespace soft20181_starter.Pages
{
    public class MyBookingsModel : PageModel
    {
        private readonly EventAppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public MyBookingsModel(EventAppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<EventBooking> Bookings { get; set; } = new();

        [TempData]
        public string? FeedbackMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            Bookings = await _context.EventBookings
                .Include(b => b.Event)
                .Where(b => b.UserId == user.Id)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostCancelAsync(int bookingId)
        {
            var booking = await _context.EventBookings
                .Include(b => b.Event)
                .FirstOrDefaultAsync(b => b.Id == bookingId);

            var user = await _userManager.GetUserAsync(User);
            if (booking == null || user == null || booking.UserId != user.Id)
                return Forbid();

            // Decrement attendee count
            if (booking.Event.CurrentAttendees > 0)
            {
                booking.Event.CurrentAttendees--;
            }

            _context.EventBookings.Remove(booking);
            await _context.SaveChangesAsync();

            FeedbackMessage = $"Booking for '{booking.Event.Name}' has been canceled.";
            return RedirectToPage();
        }
    }
}
