using IslandDrive.Web.Models;

namespace IslandDrive.Web.Services
{
    public interface IBookingService
    {
        IEnumerable<Booking> All();
        Booking? Find(int id);
        void Add(Booking booking);
        bool Cancel(Booking booking);
        bool CheckOut(Booking booking, string agentId);
        bool CheckIn(Booking booking, string agentId);
    }
}
