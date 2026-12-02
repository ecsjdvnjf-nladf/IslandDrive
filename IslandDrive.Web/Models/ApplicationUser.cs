using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace IslandDrive.Web.Models;

public sealed class ApplicationUser : IdentityUser
{
    [Required, MaxLength(120)]
    public string FullName { get; set; } = "";

    [Required]
    public DateTime DateOfBirth { get; set; }

    [Required, MaxLength(50)]
    public string LicenseNumber { get; set; } = "";
}
