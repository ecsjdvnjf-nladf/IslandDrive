using System.ComponentModel.DataAnnotations;
namespace RentalDriver.Models
{
    public class BookingExtra
    {
        public int BookingId { get; set; }
        public Booking? Booking { get; set; }
        public int ExtraId { get; set; }
        public Extra? Extra { get; set; }
        public decimal PriceCharged { get; set; }
    }
}
