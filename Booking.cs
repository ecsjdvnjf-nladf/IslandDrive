using System.ComponentModel.DataAnnotations;
namespace RentalDriver.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public Vehicle? Vehicle { get; set; }
        public string CustomerId { get; set; } = "";
        public Applicationuser? Customer { get; set; }
        public string? CheckoutAgentId { get; set; }
        public Applicationuser? CheckoutAgent { get; set; }
        public string? CheckinAgentId { get; set; }
        public Applicationuser? CheckinAgent { get; set; }
        public DateTime PickupDateTime { get; set; }
        public DateTime ReturnDateTime { get; set; }
        public string Status { get; set; } = "";
        public decimal TotalPrice { get; set; }
        public decimal LateCharge { get; set; }
        public int? PromoCodeId { get; set; }
        public PromoCode? PromoCode { get; set; }
        public List<BookingExtra> BookingExtras { get; set; } = [];



    }
}
