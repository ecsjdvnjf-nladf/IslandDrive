using System.ComponentModel.DataAnnotations;
namespace RentalDriver.Models
{
    public class PromoCode
    {
        public int Id { get; set; }
        public string Code { get; set; } = "";
        public decimal Discountpercentage { get; set; }
        public DateTime ExpiryDate { get; set; }
        public List<Booking> Bookings { get; set; } = [];
    }
}
