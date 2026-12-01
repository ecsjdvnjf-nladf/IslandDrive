using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace RentalDriver.Models
{
    public class Applicationuser : IdentityUser
    {
        [Required]
        public string FullName { get; set; } = "";
        public DateTime DateOfBirth { get; set; }

        [Required]
        public string LicenseNumber { get; set; } = "";
    }
}
