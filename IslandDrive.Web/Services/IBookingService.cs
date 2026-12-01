using IslandDrive.Web.Models;

namespace IslandDrive.Web.Services
{
    public interface IBookingService
    {
        IEnumerable<Booking> All();
    }
}
