using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RentalDriver.Models;

namespace RentalDriver.Controllers
{
    public class VehicleController : Controller
    {
        private readonly IslandDriverContext _context;
        private readonly ILogger<VehicleController> _logger;

        public VehicleController(IslandDriverContext context, ILogger<VehicleController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [Authorize(Roles = "Admin,RentalStaff")]
        public async Task<IActionResult> Index()
        {
            var vehicles = await _context.Vehicles
                .Include(v => v.VehicleCategory)
                .AsNoTracking()
                .OrderBy(v => v.Make)
                .ToListAsync();
            return View(vehicles);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Vehicle vehicle)
        {
            if (!ModelState.IsValid) { return View(vehicle); }

            try
            {
                _context.Add(vehicle);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
               when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                _logger.LogWarning(ex, "Duplicate value {Plate}", vehicle.LicensePlate);
                ModelState.AddModelError(nameof(vehicle.LicensePlate), "A vehicle with this license plate already exists.");
            }

            catch (DbUpdateException ex)
               when (ex.InnerException is SqlException { Number: 547 })
            {
                _logger.LogWarning(ex, "Foreign key conflict for vehicle {Plate}", vehicle.LicensePlate);
                ModelState.AddModelError("", "Cannot complete action due to related records.");
            }

            return View(vehicle);

        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Dashboard()
        {
            var revenueByCategory = await _context.Bookings
                .GroupBy(b => b.Vehicle!.VehicleCategory!.Name)
                .Select(g => new
                {
                    Category = g.Key,
                    Count = g.Count(),
                    Total = g.Sum(b => b.TotalPrice)
                })
                .ToListAsync();

            return View(revenueByCategory);
        }
    }
}

