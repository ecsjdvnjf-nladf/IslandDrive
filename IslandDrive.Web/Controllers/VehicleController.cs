using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using IslandDrive.Web.Services;
using IslandDrive.Web.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace IslandDrive.Web.Controllers
{
    [Route("vehicles")]
    [Authorize]
    public class VehicleController : Controller
    {
        private readonly IVehicleService _vehicles;
        public VehicleController(IVehicleService v) => _vehicles = v;


        [HttpGet("{id:int}/{slug?}",Name ="VehicleDetails")]
        [AllowAnonymous]
        public IActionResult Details(int id, string? slug)
        {
            var v = _vehicles.Find(id);
            if (v is null) return NotFound();

            var canonical = $"{v.Year}-{v.Make}-{v.Model}".ToLowerInvariant().Replace(' ', '-');

            if (slug == canonical)
                return View(v);

            return RedirectToActionPermanent(nameof(Details), new { id, slug = canonical });
        }

        [HttpGet("plate/{plate:regex(^\\d{{4}} [[A-Z]] {{2}}$)}")]
        [AllowAnonymous]
        public IActionResult ByPlate(string plate)
        {
            var v = _vehicles.FindByPlate(plate);
            if (v is null) return NotFound();
            return RedirectToAction(nameof(Details), new { id = v.Id });
        }

        [HttpGet("category/{category:alpha}")]
        [AllowAnonymous]
        public IActionResult ByCategory(string category) => View(_vehicles.ByCategory(category).ToList());

        [HttpGet("add")]
        [Authorize(Roles = "Admin,Agent")]
        public IActionResult Add()
        {
            ViewBag.Categories = new SelectList(new[] { "Economy", "Compact", "SUV", "Van", "Luxury", "Pickup" });
            return View(new VehicleFormViewModel());
        }

        [HttpPost("add"), ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Agent")]
        public IActionResult Add(VehicleFormViewModel form)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(new[] { "Economy", "Compact", "SUV", "Van", "Luxury", "Pickup" });
                return View(form);
            }

            TempData["Message"] = "Vehicle Added";
            return RedirectToAction(nameof(ByCategory), new { category = form.Category.ToLower() });
        }
    }
}
