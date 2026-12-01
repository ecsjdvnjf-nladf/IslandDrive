
namespace IslandDrive.Web.Models
{
    public record CalendarDay(DateTime Date, IEnumerable<Booking> Bookings);
}
