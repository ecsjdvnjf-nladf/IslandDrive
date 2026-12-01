using System.ComponentModel.DataAnnotations;
using System.IO.Pipes;

namespace IslandDrive.Web.Models;

public class Vehicle : IValidatableObject
{
    public int Id { get; set; }

    [Required, MaxLength(40), MinLength(2)]
    public string Make { get; set; } = " ";

    [Required, MaxLength(40), MinLength(1)]
    public string Model { get; set; } = " ";
    public int Year { get; set; }

    [Required]
    [RegularExpression(@"^\d{4} ? [A-Z]{2}$", 
        ErrorMessage = "Ensure licence plate has four digits then two capital letters.(Eg. 5821 HK)")]
    public string Plate { get; set; } = " ";

    [Required]
    public string Category = " ";

    [Range(5, 15)]
    public int Seats { get; set; }

    public Transmission Transmission { get; set; }

    [Range(3000,50000)]
    public decimal DailyRate { get; set; }

    [Range(0, int.MaxValue)]
    public int Mileage { get; set; }

    public VehiclesStatus Status { get; set; } = VehiclesStatus.Active;

    [MinLength(1, ErrorMessage ="Add atleast one photo.")]
    [MaxLength(5, ErrorMessage = "No more than five photos can be added.")]
    public List<VehiclePhoto> Photos { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext ctx)
    {
        int max = DateTime.Now.Year + 1;
        if (Year < 2010 || Year > max)
          yield return new ValidationResult($"Year must be between 2010 and {max}.", new[] { nameof(Year) });

        if (Photos.Count(p => p.IsMain) != 1)
            yield return new ValidationResult("There must be only one main photo.", new[] { nameof(Photos) });
    }

}
