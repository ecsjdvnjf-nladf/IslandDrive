using IslandDrive.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace IslandDrive.Web.Controllers
{
    public class BookingController : Controller
    {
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
        public IActionResult Create(BookingFormViewModel form)
        {
            if (!ModelState.IsValid)
                return View(form);

            TempData["Message"] = "Vehicle booked successfully!";
            return RedirectToAction("Index", "Home");
        }
    }
}
