using System.ComponentModel.DataAnnotations;

namespace IslandDrive.Web.Models;

public sealed class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";

    public string? ReturnUrl { get; set; }
}

public sealed class RegisterViewModel : IValidatableObject
{
    [Required, StringLength(120)]
    public string FullName { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required, DataType(DataType.Password), Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = "";

    [Required, DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }

    [Required]
    public string LicenseNumber { get; set; } = "";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DateOfBirth > DateTime.Today.AddYears(-21))
            yield return new ValidationResult("You must be at least 21 years old.", new[] { nameof(DateOfBirth) });
    }
}
