//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.RazorPages;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using soft20181_starter.Models;

//namespace soft20181_starter.Pages
//{
//    public class EventDetailModel : PageModel
//    {
//        private readonly EventAppDbContext _context;
//        private readonly UserManager<AppUser> _userManager;

//        public EventDetailModel(EventAppDbContext context, UserManager<AppUser> userManager)
//        {
//            _context = context;
//            _userManager = userManager;
//        }

//        [BindProperty]
//        public TheEvent TheEvent { get; set; }

//        public bool AlreadyBooked { get; set; }
//        public bool IsFavorited { get; set; }

//        public async Task<IActionResult> OnGetAsync(int id)
//        {
//            TheEvent = await _context.Events.FirstOrDefaultAsync(e => e.Id == id);
//            if (TheEvent == null) return NotFound();

//            if (User.Identity.IsAuthenticated)
//            {
//                var userId = _userManager.GetUserId(User);
//                AlreadyBooked = await _context.EventBookings.AnyAsync(b => b.EventId == id && b.UserId == userId);
//                IsFavorited = await _context.FavoriteEvents.AnyAsync(f => f.EventId == id && f.UserId == userId);
//            }

//            return Page();
//        }

//        public async Task<IActionResult> OnPostAsync()
//        {
//            int eventId = Convert.ToInt32(Request.Form["eventId"]);
//            TheEvent = await _context.Events.FirstOrDefaultAsync(e => e.Id == eventId);
//            if (TheEvent == null) return NotFound();

//            var user = await _userManager.GetUserAsync(User);
//            if (user == null) return Challenge();

//            bool alreadyBooked = await _context.EventBookings.AnyAsync(b => b.EventId == eventId && b.UserId == user.Id);
//            if (alreadyBooked)
//            {
//                TempData["ErrorMessage"] = "You already booked this event.";
//                return RedirectToPage("EventDetail", new { id = eventId });
//            }

//            if (TheEvent.CurrentAttendees >= TheEvent.MaxAttendees)
//            {
//                TempData["ErrorMessage"] = "Event is full.";
//                return RedirectToPage("EventDetail", new { id = eventId });
//            }

//            _context.EventBookings.Add(new EventBooking
//            {
//                EventId = eventId,
//                UserId = user.Id,
//                UserName = user.UserName ?? "Unknown",
//                UserEmail = user.Email ?? "unknown@example.com"
//            });

//            TheEvent.CurrentAttendees++;
//            await _context.SaveChangesAsync();

//            TempData["SuccessMessage"] = "You have successfully booked this event!";
//            return RedirectToPage("EventDetail", new { id = eventId });
//        }

//        public async Task<IActionResult> OnPostToggleFavoriteAsync(int id)
//        {
//            var user = await _userManager.GetUserAsync(User);
//            if (user == null) return Challenge();

//            var existing = await _context.FavoriteEvents.FirstOrDefaultAsync(f => f.UserId == user.Id && f.EventId == id);
//            if (existing != null)
//                _context.FavoriteEvents.Remove(existing);
//            else
//                _context.FavoriteEvents.Add(new FavoriteEvent { EventId = id, UserId = user.Id });

//            await _context.SaveChangesAsync();
//            return RedirectToPage("EventDetail", new { id });
//        }
//    }
//}


using System;
using System.Collections.Generic;      
using System.Linq;                    
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using soft20181_starter.Models;

namespace soft20181_starter.Pages
{
    public class EventDetailModel : PageModel
    {
        private readonly EventAppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public EventDetailModel(EventAppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public TheEvent TheEvent { get; set; }

        public List<TheEvent> SuggestedEvents { get; private set; } = new();

        public bool AlreadyBooked { get; set; }
        public bool IsFavorited { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            // 1) load the main event
            TheEvent = await _context.Events.FirstOrDefaultAsync(e => e.Id == id);
            if (TheEvent == null)
                return NotFound();

            var others = await _context.Events
                .Where(e => e.Category == TheEvent.Category && e.Id != id)
                .ToListAsync();

            SuggestedEvents = others
                .OrderBy(_ => Guid.NewGuid())
                .Take(4)
                .ToList();

            if (User.Identity.IsAuthenticated)
            {
                var userId = _userManager.GetUserId(User);
                AlreadyBooked = await _context.EventBookings
                    .AnyAsync(b => b.EventId == id && b.UserId == userId);
                IsFavorited = await _context.FavoriteEvents
                    .AnyAsync(f => f.EventId == id && f.UserId == userId);
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            int eventId = Convert.ToInt32(Request.Form["eventId"]);
            TheEvent = await _context.Events.FirstOrDefaultAsync(e => e.Id == eventId);
            if (TheEvent == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            if (await _context.EventBookings
                    .AnyAsync(b => b.EventId == eventId && b.UserId == user.Id))
            {
                TempData["ErrorMessage"] = "You already booked this event.";
                return RedirectToPage("EventDetail", new { id = eventId });
            }

            if (TheEvent.CurrentAttendees >= TheEvent.MaxAttendees)
            {
                TempData["ErrorMessage"] = "Event is full.";
                return RedirectToPage("EventDetail", new { id = eventId });
            }

            _context.EventBookings.Add(new EventBooking
            {
                EventId = eventId,
                UserId = user.Id,
                UserName = user.UserName ?? "Unknown",
                UserEmail = user.Email ?? "unknown@example.com"
            });

            TheEvent.CurrentAttendees++;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "You have successfully booked this event!";
            return RedirectToPage("EventDetail", new { id = eventId });
        }

        public async Task<IActionResult> OnPostToggleFavoriteAsync(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var existing = await _context.FavoriteEvents
                .FirstOrDefaultAsync(f => f.UserId == user.Id && f.EventId == id);

            if (existing != null)
                _context.FavoriteEvents.Remove(existing);
            else
                _context.FavoriteEvents.Add(new FavoriteEvent { EventId = id, UserId = user.Id });

            await _context.SaveChangesAsync();
            return RedirectToPage("EventDetail", new { id });
        }
    }
}
