using System.ComponentModel.DataAnnotations;

namespace IslandDrive.Web.Models
{
    public class ExtraOptions
    {
        public int Id { get; set; }
        public string Name { get; set; } = " ";
        public bool Selected { get; set; }
    }
    public class BookingFormViewModel : IValidatableObject
    {
        public int VehicleId { get; set; }

        [Required(ErrorMessage = "Please enter your date of birth.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        [MinLength(21)]
        public DateTime DateOfBirth { get; set; }


        [Required(ErrorMessage ="Please enter the number on your driver's licence.")]
        [Display(Name ="Driver's Licence Number")]
        public string LicenceNumber { get; set; } = "";

        [Required(ErrorMessage = "Please select a pickup time.")]
        [Display(Name ="PickUp")]
        public DateTime PickUp { get; set; } = DateTime.Now.AddDays(1);

        [Required(ErrorMessage = "Please select a return date.")]
        [Display(Name = "Return")]
        public DateTime Return { get; set; } = DateTime.Now.AddDays(1);

        public List<ExtraOptions> Extras { get; set; } = new();


        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (Return <= PickUp)
            {
                yield return new ValidationResult("Return must be after Pickup date and time.", new[] { nameof(Return) });  
            }

            else
            {
                var days = Math.Ceiling((Return - PickUp).TotalDays);
                if (days < 1 || days > 30)
                    yield return new ValidationResult("A rental should be between 1 and 30 days.", new[] { nameof(Return) });
            }

            if (PickUp < DateTime.Now.AddHours(2))
                yield return new ValidationResult("Pickup must be atleast 2 hours from now.", new[] { nameof(PickUp) });
        }

    }
}
