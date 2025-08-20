using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using soft20181_starter.Models;
using QRCoder;

namespace soft20181_starter.Pages
{
    public class TicketModel : PageModel
    {
        private readonly EventAppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public TicketModel(EventAppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public EventBooking? Booking { get; set; }
        public string? QrCodeBase64 { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            Booking = await _context.EventBookings
                .Include(b => b.Event)
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == user.Id);

            if (Booking == null)
                return NotFound();

            // Generate QR Code (Base64)
            var qrContent = $"BookingID:{Booking.Id};User:{Booking.UserName};Event:{Booking.Event.Name};Date:{Booking.Event.DateTime}";
            var qrGenerator = new QRCodeGenerator();
            var qrCodeData = qrGenerator.CreateQrCode(qrContent, QRCodeGenerator.ECCLevel.Q);
            var base64Qr = new Base64QRCode(qrCodeData);
            QrCodeBase64 = base64Qr.GetGraphic(20);

            return Page();
        }
    }
}
