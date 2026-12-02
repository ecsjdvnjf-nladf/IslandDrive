using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using RentalDriver.Models;
using System.Diagnostics;

namespace RentalDriver.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult StyleGuide()
        {
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var feature = HttpContext.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
            _logger.LogError(feature?.Error, "An unhandled error at {Path}.", feature?.Path);

            ViewBag.Message = feature?.Error switch
            {
                DbUpdateConcurrencyException => "Someone else has updated this record. Please try again.",
                DbUpdateException => "This database could not save your changes. Please try again, and if the problem persists see your system administrator.",
                SqlException or RetryLimitExceededException => "The database is not available. Please try again, and if the problem persists see your system administrator.",
                _ => "An unexpected error occurred. Please try again, and if the problem persists see your system administrator."
            };

            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
