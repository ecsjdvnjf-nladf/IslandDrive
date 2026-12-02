using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace RentalDriver.Controllers
{
    public class AdminController : Controller
    {
        private readonly IslandDriverContext _context;

        public AdminController(IslandDriverContext context)
        {
            _context = context;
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

            ViewBag.RevenueByCategory = revenueByCategory;
            return View();
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            int size = 10;
            var paged = await _context.Vehicles
                .OrderBy(v => v.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();

            return View(paged);
        }
    }
}
