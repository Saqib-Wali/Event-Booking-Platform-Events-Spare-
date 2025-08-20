using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using soft20181_starter.Models;

namespace soft20181_starter.Pages.Admin
{
    public class BookingsModel : PageModel
    {
        private readonly EventAppDbContext _context;

        public BookingsModel(EventAppDbContext context)
        {
            _context = context;
        }

        public List<EventBooking> Bookings { get; set; } = new();

        [TempData]
        public string? FeedbackMessage { get; set; }

        public async Task OnGetAsync()
        {
            Bookings = await _context.EventBookings
                .Include(b => b.Event)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var booking = await _context.EventBookings
                .Include(b => b.Event)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
            {
                FeedbackMessage = "Booking not found.";
                return RedirectToPage();
            }

            // Decrement attendee count
            if (booking.Event != null && booking.Event.CurrentAttendees > 0)
            {
                booking.Event.CurrentAttendees--;
            }

            _context.EventBookings.Remove(booking);
            await _context.SaveChangesAsync();

            FeedbackMessage = "Booking has been successfully deleted.";
            return RedirectToPage();
        }
    }
}
