using Microsoft.AspNetCore.Mvc;
using IslandDrive.Web.Services;


namespace IslandDrive.Web.ViewComponents
{
    public class AvailableTodayViewComponent : ViewComponent
    {
        private readonly IVehicleService _vehicles;

        public AvailableTodayViewComponent(IVehicleService vehicles)
        {
            _vehicles = vehicles;
        }

        public IViewComponentResult Invoke(int count)
        {
            return View(_vehicles.AvailableToday(count).ToList());
        }

    }
}
