using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.ExceptionServices;
using IslandDrive.Web.Models;
using IslandDrive.Web.Services;

namespace IslandDrive.Web.Controllers
{
    public class CalendarController : Controller
    { 
        private readonly IBookingService _bookings;
        public CalendarController(IBookingService b) => _bookings = b;
        public async Task<IActionResult> Index(int year, int? month)
        {
            if (month is null)
            {
                return View("Year", year);
            }

            var start = new DateTime(year, month.Value, 1);
            var days = Enumerable.Range(0, DateTime.DaysInMonth(year, month.Value))
                .Select(i => start.AddDays(i))
                .Select(d => new CalendarDay(d, _bookings.All().Where(b => b.PickUp.Date == d || b.Return.Date == d)))
                .ToList();

            return View("Month", new MonthViewModel(start, days));
        }
    }
}
