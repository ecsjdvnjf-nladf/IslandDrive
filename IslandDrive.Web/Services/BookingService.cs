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

        public Booking? Find(int id) => _bookings.SingleOrDefault(b => b.Id == id);

        public void Add(Booking booking)
        {
            booking.Id = _bookings.Count == 0 ? 1 : _bookings.Max(b => b.Id) + 1;
            _bookings.Add(booking);
        }

        public bool Cancel(Booking booking)
        {
            if (booking.Status is "CheckedOut" or "CheckedIn") return false;
            booking.Status = "Cancelled";
            return true;
        }

        public bool CheckOut(Booking booking, string agentId)
        {
            if (booking.Status != "Booked" || booking.CheckoutAgentId is not null) return false;
            booking.CheckoutAgentId = agentId;
            booking.Status = "CheckedOut";
            return true;
        }

        public bool CheckIn(Booking booking, string agentId)
        {
            if (booking.Status != "CheckedOut" || booking.CheckoutAgentId != agentId) return false;
            booking.CheckinAgentId = agentId;
            booking.Status = "CheckedIn";
            return true;
        }
    }
}
