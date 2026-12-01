using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentalDriver.Models;

namespace RentalDriver.Controllers
{
    public class BookingController : Controller
    {
        private readonly IslandDriverContext _context;
        private readonly ILogger<BookingController> _logger;

        public BookingController(IslandDriverContext context, ILogger<BookingController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            if (!ModelState.IsValid) 
            { 
                return View(booking); 
            }

            _context.Bookings.Add(booking);

            try
            { 
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError(ex, "Concurrency conflict on vehicle {VehicleId}", booking.VehicleId);
                TempData["Message"] = "This car was just booked - please choose another";
                return RedirectToAction(nameof(Index));
            }
            return View(booking);   
        }
    }
}
