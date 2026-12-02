using System.ComponentModel.DataAnnotations;
namespace RentalDriver.Models
{
    public class Extra
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public string PriceType { get; set; } = "";
        public List<BookingExtra> BookingExtras { get; set; } = [];
    }
}
