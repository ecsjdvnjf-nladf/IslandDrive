using System.ComponentModel.DataAnnotations;
namespace RentalDriver.Models
{
    public class VehicleCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public List<Vehicle> Vehicles { get; set; } = [];
    }
}
