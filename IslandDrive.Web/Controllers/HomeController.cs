using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using IslandDrive.Web.Models;
using Microsoft.AspNetCore.Components;

namespace IslandDrive.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult About()
    {
        var open = new List<OpeningHours>
        {
            new(DayOfWeek.Monday, "8:30", "20:00"),
            new(DayOfWeek.Tuesday, "8:30", "20:00"),
            new(DayOfWeek.Wednesday, "8:30", "20:00"),
            new(DayOfWeek.Thursday, "8:30", "20:00"),
            new(DayOfWeek.Friday, "8:30", "20:00"),
            new(DayOfWeek.Saturday, "8:30", "20:00"),
            new(DayOfWeek.Sunday, "8:30", "20:00"),
        };

        return View(open);
    }
  
}
  public record OpeningHours(DayOfWeek Day, string Open, string Close);