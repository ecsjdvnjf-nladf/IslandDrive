using System.ComponentModel.DataAnnotations;

namespace RentalDriver.Models
{
    public class Vehicle
    {
        public int Id { get; set; }

        [Required]
        [StringLength(40, MinimumLength = 2)]
        public string Make { get; set; } = "";

        [Required]
        [StringLength(40, MinimumLength = 1)]
        public string Model { get; set; } = "";

        [Range(2010, 2027)]
        public int Year { get; set; }

        [Required]
        [RegularExpression(@"^\d{4}\s?[A-Z]{2}$")]
        public string LicensePlate { get; set; } = "";

        public int VehicleCategoryId { get; set; }

        public VehicleCategory? VehicleCategory { get; set; }

        [Range(5, 15)]
        public int Seats { get; set; }

        public string Transmission { get; set; } = "";

        [Range(3000, 50000)]
        public decimal DailyRate { get; set; }

        public int Mileage { get; set; }
        public string Status { get; set; } = "";
        public List<VehiclePhoto> VehiclePhotos { get; set; } = [];

        [Timestamp]
        public byte[] RowVersion { get; set; } = [];
    }
}
