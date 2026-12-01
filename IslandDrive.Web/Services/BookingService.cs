using System.Reflection.Metadata.Ecma335;
using IslandDrive.Web.Models;

namespace IslandDrive.Web.Services
{
    public class BookingService : IBookingService
    {
        private readonly List<Booking> _bookings = new()
        {
            new Booking {Id=1, VehicleId= 1, PickUp= new DateTime(2026, 12, 3, 10, 0, 0), Return = new DateTime(2026, 12, 7, 10,0,0) },
        };

        public IEnumerable<Booking> All() => _bookings;
    }
}
