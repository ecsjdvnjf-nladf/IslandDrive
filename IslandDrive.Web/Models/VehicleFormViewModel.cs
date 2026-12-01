using Microsoft.AspNetCore.Connections.Features;
using System.ComponentModel.DataAnnotations;

namespace IslandDrive.Web.Models
{
    public class VehicleFormViewModel : IValidatableObject
    {
        [Required(ErrorMessage="Please enter a make."), MaxLength(40), MinLength(2)]
        [Display(Name ="Make")]
        public string Make { get; set; } = " ";

        [Required(ErrorMessage ="Please enter a model."), MaxLength(40), MinLength(1)]
        [Display(Name ="Model")]
        public string Model { get; set; } = " ";

        [Display(Name = "Year")]
        public int Year { get; set; }

        [Required]
        [RegularExpression(@"^\d{4} ? [A-Z]{2}$",
            ErrorMessage = "Ensure licence plate has four digits then two capital letters.(Eg. 5821 HK)")]
        [Display(Name = "Licence Plate")]
        public string Plate { get; set; } = " ";

        [Required(ErrorMessage ="Please select a category.")]
        public string Category = " ";

        [Range(5, 15, ErrorMessage ="Seats must be between 5 and 15.")]
        public int Seats { get; set; }

        public Transmission Transmission { get; set; }

        [Range(3000, 50000, ErrorMessage ="Daily Rate must be between $3000 and $50,000.")]
        [Display(Name = "Display Rate")]
        public decimal DailyRate { get; set; }

        [Range(0, int.MaxValue, ErrorMessage ="Mileage cannot be a negative value.")]
        public int Mileage { get; set; }

        public VehiclesStatus Status { get; set; } 

        public IEnumerable<ValidationResult> Validate(ValidationContext ctx)
        {
            int max = DateTime.Now.Year + 1;
            if (Year < 2010 || Year > max)
                yield return new ValidationResult($"Year must be between 2010 and {max}.", new[] { nameof(Year) });
        }
    }
}
