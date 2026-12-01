using System.ComponentModel.DataAnnotations;
namespace RentalDriver.Models
{
    public class VehiclePhoto
    {
        public int Id { get; set; }
        public string FileName { get; set; } = "";
        public string AltText { get; set; } = "";
        public int DisplayOrder { get; set; }
        public bool IsMainPhoto { get; set; }
        public int VehicleId { get; set; }
        public Vehicle? Vehicle { get; set; }

    }
}
