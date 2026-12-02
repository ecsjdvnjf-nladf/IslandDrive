using IslandDrive.Web.Models;
using IslandDrive.Web.Authorization;
using IslandDrive.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IslandDrive.Web.Controllers
{
    [Authorize]
    public class BookingController(IBookingService bookings, IAuthorizationService authorization) : Controller
    {
        [HttpGet]
        [Authorize(Roles = "Customer")]
        [HttpGet]
        public IActionResult Create(int vehicleId)
        {
            var form = new BookingFormViewModel
            {
                VehicleId = vehicleId,
                Extras = new List<ExtraOptions>
                {
                    new() {Id=1, Name= "Child seat ($1000JMD a day)"},
                    new() {Id=2, Name= "GPS ($800JMD a day)"},
                    new () {Id=3, Name= "Additional Driver ($3000JMD) "},
                }
            };

            return View(form);
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Customer")]
        public IActionResult Create(BookingFormViewModel form)
        {
            if (!ModelState.IsValid)
                return View(form);

            var booking = new Booking
            {
                VehicleId = form.VehicleId,
                CustomerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
                PickUp = form.PickUp,
                Return = form.Return
            };
            bookings.Add(booking);
            TempData["Message"] = "Vehicle booked successfully!";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [Authorize(Roles = "Customer,Agent,Admin")]
        public async Task<IActionResult> Index()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var visible = User.IsInRole("Admin") || User.IsInRole("Agent")
                ? bookings.All()
                : bookings.All().Where(b => b.CustomerId == currentUserId);
            return View(visible.ToList());
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Cancel(int id)
        {
            var booking = bookings.Find(id);
            if (booking is null) return NotFound();
            if (!(await authorization.AuthorizeAsync(User, booking, new BookingRequirement("view"))).Succeeded)
                return Forbid();
            if (!bookings.Cancel(booking)) return BadRequest("This booking cannot be cancelled.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Agent,Admin")]
        public async Task<IActionResult> CheckOut(int id)
        {
            var booking = bookings.Find(id);
            if (booking is null) return NotFound();
            if (!(await authorization.AuthorizeAsync(User, booking, new BookingRequirement("checkout"))).Succeeded)
                return Forbid();
            if (!bookings.CheckOut(booking, User.FindFirstValue(ClaimTypes.NameIdentifier)!)) return BadRequest();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Agent,Admin")]
        public async Task<IActionResult> CheckIn(int id)
        {
            var booking = bookings.Find(id);
            if (booking is null) return NotFound();
            if (!(await authorization.AuthorizeAsync(User, booking, new BookingRequirement("checkin"))).Succeeded)
                return Forbid();
            if (!bookings.CheckIn(booking, User.FindFirstValue(ClaimTypes.NameIdentifier)!)) return BadRequest();
            return RedirectToAction(nameof(Index));
        }
    }
}
